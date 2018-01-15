using BaseObjects;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using System.Collections.Generic;
using System.IO;

namespace UpdateDocumentsAddIn
{
    public class UpdateDocumentsViewModel : NotifyableObject
    {

        #region Constructors

        /// <summary>
        /// This Constructor is only used for design time purposes and should NOT be used for run-time creation
        /// </summary>
        public UpdateDocumentsViewModel() { }

        /// <summary>
        /// Creates an instance of the UpdateDocumentsViewModel Object
        /// This is the required runtime Constructor for this class
        /// </summary>
        /// <param name="swApp">SolidWorks Application instance</param>
        public UpdateDocumentsViewModel(SldWorks swApp)
        {
            this.swApp = swApp;
            NotifyPropertyChanged(nameof(IsLoaded));
            NotifyPropertyChanged(nameof(SolidWorksVersion));
            NotifyPropertyChanged(nameof(VersionKey));
        }

        #endregion

        #region Properties & Fields

        SldWorks swApp;

        Dictionary<string, List<string>> processedDocuments = new Dictionary<string, List<string>>();
        List<string> openDocuments = new List<string>();

        const string VersionProperty = "VersionInfo";
        static readonly List<string> ExcludedFeatureTypes = new List<string>() { "HistoryFolder", "FavoriteFolder", "SensorFolder", "DocsFolder", "DetailCabinet", "CommentsFolder", "EqnFolder", "Reference", "MateGroup", "MateUpdatePoint", "SolidBodyFolder", "SurfaceBodyFolder", "MaterialFolder", "EnvFolder", "InContextFeatHolder" };

        /// <summary>
        /// Is True if SolidWorks is loaded and connected to this addin
        /// </summary>
        public bool IsLoaded
        {
            get { return swApp != null; }
        }

        /// <summary>
        /// Returns a unique SHA256 Hash based on the options defined in this addin
        /// </summary>
        public string VersionKey
        {
            get { return SettingsControls.GetVersionKey(SolidWorksVersion); }
        }

        /// <summary>
        /// Returns the currently running SolidWorks Version (ie. SolidWorks 2018)
        /// </summary>
        public int SolidWorksVersion
        {
            get { return swApp != null ? swApp.GetLatestSupportedFileVersion() : 0; }
        }

        #endregion

        #region Commands

        DelegateCommand updateActiveDocumentsCommand;

        public DelegateCommand UpdateActiveDocumentsCommand
        {
            get { return updateActiveDocumentsCommand ?? (updateActiveDocumentsCommand = new DelegateCommand(UpdateActiveDocuments)); }
        }

        DelegateCommand importSettingsCommand;

        public DelegateCommand ImportSettingsCommand
        {
            get { return importSettingsCommand ?? (importSettingsCommand = new DelegateCommand(SettingsControls.ImportSettings)); }
        }

        DelegateCommand exportSettingsCommand;

        public DelegateCommand ExportSettingsCommand
        {
            get { return exportSettingsCommand ?? (exportSettingsCommand = new DelegateCommand(SettingsControls.ExportSettings)); }
        }

        DelegateCommand resetSettingsCommand;

        public DelegateCommand ResetSettingsCommand
        {
            get { return resetSettingsCommand ?? (resetSettingsCommand = new DelegateCommand(SettingsControls.ResetSettings)); }
        }

        #endregion

        #region UpdateTools

        /// <summary>
        /// Checks if the specified ModelDocument needs to be updated
        /// </summary>
        /// <param name="swModel">ModelDocument to check for update</param>
        /// <param name="configurationName">Name of the configuration to check, if blank it will check the currently active configuration</param>
        /// <returns>True if the model needs to be updated</returns>
        public bool CheckToUpdateModel(ModelDoc2 swModel, string configurationName = "")
        {
            if (swModel == null) return false;
            if (swModel.IsOpenedReadOnly()) return false;

            if (CheckIfProcessed(swModel.GetPathName(), configurationName)) return false;

            if (Properties.Settings.Default.UpdateAllFiles) return true;

            if (!string.IsNullOrEmpty(configurationName)) return !CheckVersionMatches(swModel, configurationName);

            foreach (string configurarationInFile in swModel.GetConfigurationNames())
            {
                if (!CheckVersionMatches(swModel, configurarationInFile)) return true;
            }

            return false;
        }

        public static swInConfigurationOpts_e GetConfigurationOption(string configurationName)
        {
            return string.IsNullOrEmpty(configurationName) ? swInConfigurationOpts_e.swAllConfiguration : swInConfigurationOpts_e.swSpecifyConfiguration;
        }

        private void RemoveAppearancesFromBodiesAndFaces(PartDoc swPart, string configurationName)
        {
            if (swPart == null) return;

            var bodies = swPart.GetBodies2((int)swBodyType_e.swAllBodies, false);
            if (bodies == null) return;

            int configurationOption = (int)GetConfigurationOption(configurationName);

            foreach (Body2 swBody in bodies)
            {
                if (Properties.Settings.Default.RemoveAppearancesFromBodies)
                {
                    swBody.RemoveMaterialProperty((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                    swBody.RemoveTexture(configurationName);
                }

                if (Properties.Settings.Default.RemoveAppearancesFromFaces) RemoveAppearancesFromFaces(swBody, configurationName);
            }
        }

        private void RemoveAppearancesFromComponents(AssemblyDoc swAssembly, string configurationName)
        {
            if (swAssembly == null || swAssembly.GetComponentCount(false) == 0) return;

            int configurationOption = (int)GetConfigurationOption(configurationName);

            foreach (Component2 swComponent in swAssembly.GetComponents(false))
            {
                swComponent.RemoveMaterialProperty2(configurationOption, configurationName);
                swComponent.RemoveTexture(configurationName);
            }
        }

        private void RemoveAppearancesFromFaces(Body2 swBody, string configurationName)
        {
            if (swBody == null || swBody.GetFaceCount() == 0) return;

            int configurationOption = (int)GetConfigurationOption(configurationName);

            foreach (Face2 swFace in swBody.GetFaces())
            {
                swFace.RemoveMaterialProperty2(configurationOption, configurationName);
                swFace.RemoveTexture2(configurationName);
            }
        }

        //private void SelectDirectoryToUpdate()
        //{
        //    swApp.SendMsgToUser2("Select Directory to Update not Implemented", (int)swMessageBoxIcon_e.swMbWarning, (int)swMessageBoxBtn_e.swMbOk);
        //}

        //private void SelectDocumentsToUpdate()
        //{
        //    swApp.SendMsgToUser2("Select Documents to Update not yet implemented", (int)swMessageBoxIcon_e.swMbWarning, (int)swMessageBoxBtn_e.swMbOk);
        //}

        private void ToggleReferenceFeatureVisibility(Feature swFeature, ModelDoc2 swModel, bool visible)
        {
            swFeature.Select2(false, 0);
            if (visible)
            {
                swModel.UnBlankRefGeom();
            }
            else
            {
                swModel.BlankRefGeom();
            }
        }

        private void UpdateActiveDocuments()
        {
            foreach (ModelDoc2 swModel in swApp.GetDocuments())
            {
                if (swModel.Visible)
                {
                    if (!openDocuments.Contains(swModel.GetPathName())) openDocuments.Add(swModel.GetPathName());
                    UpdateModel(swModel, swModel.ConfigurationManager.ActiveConfiguration.Name, true);
                }
            }
        }

        private void UpdateComponents(AssemblyDoc swAssembly)
        {
            swAssembly.ResolveAllLightWeightComponents(false);

            foreach (Component2 swComponent in swAssembly.GetComponents(true))
            {
                ModelDoc2 swComponentModel = swComponent.GetModelDoc2();
                string configurationName = swComponent.ReferencedConfiguration;

                if (swComponentModel == null)
                {
                    if (Properties.Settings.Default.UpdateSuppressedComponents) UpdateModel(swComponent.GetPathName(), swComponent.ReferencedConfiguration);
                }
                else
                {
                    UpdateModel(swComponentModel, swComponent.ReferencedConfiguration);
                }
            }
        }

        private void UpdateConfiguration(ModelDoc2 swModel, string configurationName)
        {
            //switch to the specified configuration
            if (swModel.ConfigurationManager.ActiveConfiguration.Name != configurationName) swModel.ShowConfiguration2(configurationName);

            //Update all features in the tree in regards to their display and appearances
            UpdateFeatures(swModel);

            //appearances, features, scenes
            if (Properties.Settings.Default.RemoveAppearancesFromDocument)
            {
                swModel.Extension.RemoveMaterialProperty((int)GetConfigurationOption(configurationName), configurationName);
                swModel.Extension.RemoveTexture2(configurationName);
            }

            if (swModel.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY && Properties.Settings.Default.RemoveAppearancesFromAssemblyComponents && !((Configuration)swModel.GetConfigurationByName(configurationName)).IsSpeedPak())
            {
                RemoveAppearancesFromComponents((AssemblyDoc)swModel, configurationName);
            }
            else if (swModel.GetType() == (int)swDocumentTypes_e.swDocPART && (Properties.Settings.Default.RemoveAppearancesFromBodies || Properties.Settings.Default.RemoveAppearancesFromFaces))
            {
                RemoveAppearancesFromBodiesAndFaces((PartDoc)swModel, configurationName);
            }

            UpdateScene(swModel);

            //rebuild the document
            swModel.EditRebuild3();
            //swModel.ForceRebuild3(true);
        }

        private void UpdateConfigurations(ModelDoc2 swModel)
        {
            List<string> speedPakConfigurations = new List<string>();

            foreach (string configurationName in swModel.GetConfigurationNames())
            {
                Configuration swConfiguration = swModel.GetConfigurationByName(configurationName);
                if (swConfiguration.IsSpeedPak())
                {
                    speedPakConfigurations.Add(configurationName);
                    continue;
                }

                UpdateConfiguration(swModel, swConfiguration.Name);
            }

            foreach (string configurationName in speedPakConfigurations)
            {
                Configuration swConfiguration = swModel.GetConfigurationByName(configurationName);
                swModel.ShowConfiguration2(configurationName);

                swModel.EditRebuild3();
                swConfiguration.UpdateSpeedPak();
            }
        }

        private void UpdateAnnotationDisplay(ModelDoc2 swModel)
        {
            switch (Properties.Settings.Default.AlwaysDisplayTextSameSize)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTextAtSameSizeAlways, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTextAtSameSizeAlways, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.AnnotationsUseAssemblySettings)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAnnotationsUseAssemblySettings, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAnnotationsUseAssemblySettings, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.ShowDimensionNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swShowDimensionNames, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swShowDimensionNames, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.ShowFeatureDimensions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayFeatureDimensions, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayFeatureDimensions, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.ShowDimXpertDimensions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayDimXpertDimensions, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayDimXpertDimensions, 0, false);
                    break;
            }

            //Visibility of Cosmetic Threads needs to be switched when Toggling Feature Manager Tree Items

            switch (Properties.Settings.Default.DisplayCosmeticThreads)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCosmeticThreads, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCosmeticThreads, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.DisplayShadedCosmeticThreads)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayShadedCosmeticThreads, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayShadedCosmeticThreads, 0, false);
                    break;
            }

            if (Properties.Settings.Default.ChangeDraftingStandard && File.Exists(Properties.Settings.Default.DraftingStandardFile)) swModel.Extension.LoadDraftingStandard(Properties.Settings.Default.DraftingStandardFile);
        }

        private void UpdateFeature(Feature swFeature, ModelDoc2 swModel)
        {
            switch (swFeature.GetTypeName2())
            {
                case "OriginProfileFeature":
                    switch (Properties.Settings.Default.ShowOrigins)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleReferenceFeatureVisibility(swFeature, swModel, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleReferenceFeatureVisibility(swFeature, swModel, false);
                            break;
                    }
                    break;
                case "RefPlane":
                    switch (Properties.Settings.Default.ShowPlanes)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleReferenceFeatureVisibility(swFeature, swModel, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleReferenceFeatureVisibility(swFeature, swModel, false);
                            break;
                    }
                    break;
                case "RefAxis":
                    switch (Properties.Settings.Default.ShowAxis)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleReferenceFeatureVisibility(swFeature, swModel, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleReferenceFeatureVisibility(swFeature, swModel, false);
                            break;
                        default:
                            break;
                    }
                    break;
                case "CoordSys":
                    switch (Properties.Settings.Default.ShowCoordinateSystems)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleReferenceFeatureVisibility(swFeature, swModel, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleReferenceFeatureVisibility(swFeature, swModel, false);
                            break;
                    }
                    break;
                case "RefPoint":
                    switch (Properties.Settings.Default.ShowReferencePoints)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleReferenceFeatureVisibility(swFeature, swModel, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleReferenceFeatureVisibility(swFeature, swModel, false);
                            break;
                    }
                    break;
                case "RoutePoint":
                case "ConnectionPoint":
                    switch (Properties.Settings.Default.ShowRoutingPoints)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleReferenceFeatureVisibility(swFeature, swModel, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleReferenceFeatureVisibility(swFeature, swModel, false);
                            break;
                    }
                    break;
                case "ProfileFeature":
                    swFeature.Select2(false, 0);
                    switch (Properties.Settings.Default.ShowSketches)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            swModel.UnblankSketch();
                            break;
                        case MultipleChoiceOptionEnum.No:
                            swModel.BlankSketch();
                            break;
                    }
                    break;
                case "RefCurve":
                    switch (Properties.Settings.Default.ShowCurves)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleReferenceFeatureVisibility(swFeature, swModel, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleReferenceFeatureVisibility(swFeature, swModel, false);
                            break;
                    }
                    break;
                case "CosmeticThread":
                    swFeature.Select2(false, 0);
                    switch (Properties.Settings.Default.ShowCosmeticThreads)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            swModel.ShowCosmeticThread();
                            break;
                        case MultipleChoiceOptionEnum.No:
                            swModel.HideCosmeticThread();
                            break;
                    }
                    break;
            }

            if (Properties.Settings.Default.RemoveAppearancesFromFeatures)
            {
                string configurationName = swModel.ConfigurationManager.ActiveConfiguration.Name;

                swFeature.RemoveMaterialProperty2((int)GetConfigurationOption(configurationName), configurationName);
                swFeature.RemoveTexture(false, configurationName);
            }
        }

        private void UpdateFeatureManagerDisplay(ModelDoc2 swModel)
        {
            if (Properties.Settings.Default.ChangeFeatureManagerWidth) swModel.SetFeatureManagerWidth(Properties.Settings.Default.FeatureManagerWidth);

            FeatureManager swFeatureManager = swModel.FeatureManager;

            switch (Properties.Settings.Default.ShowFeatureNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowFeatureName = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowFeatureName = false;
                    break;
            }

            switch (Properties.Settings.Default.ShowFeatureDescriptions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowFeatureDescription = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowFeatureDescription = false;
                    break;
            }

            switch (Properties.Settings.Default.GroupComponentsInAssemblyTree)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.GroupComponentInstances = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.GroupComponentInstances = false;
                    break;
            }

            switch (Properties.Settings.Default.ShowComponentNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowComponentNames = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowComponentNames = false;
                    break;
            }

            switch (Properties.Settings.Default.ShowComponentDescriptions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowComponentDescriptions = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowComponentDescriptions = false;
                    break;
            }

            switch (Properties.Settings.Default.ShowComponentConfigurationNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowComponentConfigurationNames = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowComponentConfigurationNames = false;
                    break;
            }

            switch (Properties.Settings.Default.ShowComponentConfigurationDescriptions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowComponentConfigurationDescriptions = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowComponentConfigurationDescriptions = false;
                    break;
            }

            switch (Properties.Settings.Default.ShowDisplayStateNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowDisplayStateNames = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowDisplayStateNames = false;
                    break;
            }

            //switch (Properties.Settings.Default.ShowFlatTreeView)
            //{
            //    case MultipleChoiceOptionEnum.Yes:
            //        swFeatureManager.ShowFeatureDetails = true;
            //        swFeatureManager.ViewDependencies = true;
            //        break;
            //    case MultipleChoiceOptionEnum.No:
            //        swFeatureManager.ShowHierarchyOnly = true;
            //        swFeatureManager.ViewFeatures = true;
            //        break;
            //    default:
            //        break;
            //}

        }

        private void UpdateFeatures(ModelDoc2 swModel)
        {
            FeatureManager swFeatureManager = swModel.FeatureManager;
            UpdateFeatures(swFeatureManager.GetFeatureTreeRootItem(), swModel);
        }

        private void UpdateFeatures(TreeControlItem swTreeItem, ModelDoc2 swModel)
        {
            if (swTreeItem == null) return;

            switch ((swTreeControlItemType_e)swTreeItem.ObjectType)
            {
                case swTreeControlItemType_e.swFeatureManagerItem_Unsupported:
                    UpdateFeatures(swTreeItem.GetFirstChild(), swModel);
                    break;
                case swTreeControlItemType_e.swFeatureManagerItem_Feature:
                    Feature swFeature = (Feature)swTreeItem.Object;

                    if (ExcludedFeatureTypes.Contains(swFeature.GetTypeName2())) UpdateFeatures(swTreeItem.GetFirstChild(), swModel);

                    UpdateFeature(swFeature, swModel);
                    break;
            }

            swTreeItem.Expanded = false;
            UpdateFeatures(swTreeItem.GetNext(), swModel);
        }

        public void UpdateModel(ModelDoc2 swModel, string configurationName = "", bool forceUpdate = false)
        {
            if (!forceUpdate && !CheckToUpdateModel(swModel, configurationName)) return;

            swDocumentTypes_e docType = (swDocumentTypes_e)swModel.GetType();

            if (docType != swDocumentTypes_e.swDocPART || docType != swDocumentTypes_e.swDocASSEMBLY) return;

            if (docType == swDocumentTypes_e.swDocASSEMBLY) UpdateComponents((AssemblyDoc)swModel);

            swModel = ActivateDocument(swModel);

            List<string> configurationNames = new List<string>(swModel.GetConfigurationNames());
            if (!configurationNames.Contains(configurationName)) configurationName = swModel.ConfigurationManager.ActiveConfiguration.Name;
            swModel.ShowConfiguration2(configurationName);

            //Update the Display of Reference Geometry
            UpdateReferenceGeometryDisplay(swModel);

            //Update the Display of Model Items
            UpdateModelGeometryDisplay(swModel);

            //Update the Display of Feature Manager Items
            UpdateFeatureManagerDisplay(swModel);

            //Update the Display of Annotation Items
            UpdateAnnotationDisplay(swModel);

            //Update and Perform Configuration Specific Updates
            //Appearances are handled per configuration, in case display states are being used per configuration
            UpdateConfiguration(swModel, configurationName);

            //change the view orientation and Zoom to Fit before saving
            swModel.ShowNamedView2("*Isometric", 7);
            swModel.ViewZoomtofit2();

            AddVersionProperty(swModel, configurationName);

            SaveDocument(swModel, true, !openDocuments.Contains(swModel.GetPathName()));
        }

        public void UpdateModel(string fileName, string configurationName = "", bool forceUpdate = false)
        {
            if (!File.Exists(fileName)) return;

            FileInfo fi = new FileInfo(fileName);
            if (fi.IsReadOnly) return;

            UpdateModel(OpenDocument(fileName, configurationName), configurationName, forceUpdate);
        }

        private void UpdateModelGeometryDisplay(ModelDoc2 swModel)
        {
            switch (Properties.Settings.Default.DisplaySketches)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplaySketches, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplaySketches, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.DisplaySketchRelations)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swViewSketchRelations, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swViewSketchRelations, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.DisplayCurves)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCurves, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCurves, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.DisplayLiveSectionPlanes)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLiveSections, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLiveSections, 0, false);
                    break;
            }
        }

        private void UpdateReferenceGeometryDisplay(ModelDoc2 swModel)
        {
            switch (Properties.Settings.Default.DisplayOrigins)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayOrigins, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayOrigins, 0, false);
                    break;
            }

            //Visibility of individual Origins is switched with UpdateFeatureManagerTree

            switch (Properties.Settings.Default.DisplayPlanes)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayPlanes, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayPlanes, 0, false);
                    break;
            }

            //Visibility of individual Planes is switched with UpdateFeatureManagerTree

            switch (Properties.Settings.Default.DisplayAxis)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAxes, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAxes, 0, false);
                    break;
            }

            //Visibility of individual Axis is switched with UpdateFeatureManagerTree

            switch (Properties.Settings.Default.DisplayTemporaryAxis)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTemporaryAxes, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTemporaryAxes, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.DisplayCoordinateSystems)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCoordSystems, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCoordSystems, 0, false);
                    break;
            }

            //Visibility of individual Coordinate Systems is switched with UpdateFeatureManagerTree

            switch (Properties.Settings.Default.DisplayReferencePoints)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayReferencePoints2, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayReferencePoints2, 0, false);
                    break;
            }

            //Visibility of individual ReferencePoints is switched with UpdateFeatureManagerTree

            switch (Properties.Settings.Default.DisplayRoutingPoints)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayRoutePoints, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayRoutePoints, 0, false);
                    break;
            }

            //Visibility of individual Route Points is switched with UpdateFeatureManagerTree
        }

        private void UpdateScene(ModelDoc2 swModel)
        {
            //turn the option off to keep lights when scene changes for all lights in this model
            for (int i = 0; i < swModel.GetLightSourceCount(); i++)
            {
                swModel.Extension.SetKeepLightInRenderScene(i, false);

            }

            //if a new scene has been specified, replace it with the specified scene
            if (Properties.Settings.Default.ChangeScene && File.Exists(Properties.Settings.Default.SceneFile))
            {
                swModel.Extension.InsertScene(Properties.Settings.Default.SceneFile);
            }

            //if the option to change the display style is enabled
            if (Properties.Settings.Default.ChangeDisplayStyle)
            {
                //change it
                ModelView swModelView = swModel.ActiveView;
                swModelView.DisplayMode = Properties.Settings.Default.DisplayStyle;

                switch (Properties.Settings.Default.PerspectiveView)
                {
                    case MultipleChoiceOptionEnum.Yes:
                        swModelView.DisplayMode = 10;
                        break;
                    case MultipleChoiceOptionEnum.No:
                        swModelView.DisplayMode = 11;
                        break;
                }
            }

            switch (Properties.Settings.Default.DisplayLights)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLights, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLights, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.DisplayCameras)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCameras, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCameras, 0, false);
                    break;
            }

        }

        #endregion

        #region SolidWorks IO Tools

        /// <summary>
        /// Activates a specific document in SolidWorks
        /// </summary>
        /// <param name="fileName">Full pathname of the SolidWorks document to activate</param>
        /// <param name="configurationName">Configuration name of the specified document to activate</param>
        /// <returns>ModelDoc2 Object of the activated Document</returns>
        public ModelDoc2 ActivateDocument(string fileName, string configurationName = "")
        {
            if (!File.Exists(fileName)) return null;

            int errors = 0;
            ModelDoc2 swModel = swApp.ActivateDoc3(fileName, true, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc, ref errors);

            swActivateDocError_e swErrors = (swActivateDocError_e)errors;

            if (swModel != null) swModel.ShowConfiguration2(configurationName);

            return swModel;
        }

        /// <summary>
        /// Activates a specific document in SolidWorks
        /// </summary>
        /// <param name="swModel">ModelDoc2 Object to activate in SolidWorks</param>
        /// <param name="configurationName">Name of the configuration to activate</param>
        /// <returns>ModelDoc2 object of the activated document</returns>
        public ModelDoc2 ActivateDocument(ModelDoc2 swModel, string configurationName = "")
        {
            if (swModel == null) return null;
            return ActivateDocument(swModel.GetPathName(), configurationName);
        }

        /// <summary>
        /// Get an already open document in SolidWorks
        /// </summary>
        /// <param name="fileName">Full path of the open document in SolidWorks</param>
        /// <param name="configurationName">Configuration name to activate when the document opens</param>
        /// <returns>ModelDoc2 object of the file when opened, null if the specified document could not be found in the already open documents</returns>
        public ModelDoc2 GetOpenDocument(string fileName, string configurationName = "")
        {
            foreach (ModelDoc2 swModel in GetOpenDocuments(false))
            {
                if (Compare(swModel.GetPathName(), fileName))
                {
                    swModel.ShowConfiguration2(configurationName);
                    return swModel;
                }
            }

            return null;
        }

        /// <summary>
        /// Get a List of all the open documents in SolidWorks
        /// </summary>
        /// <param name="visibleOnly">True if you only want documents that are graphically open in SolidWorks</param>
        /// <returns>List of ModelDoc2 objects open in SolidWorks</returns>
        public List<ModelDoc2> GetOpenDocuments(bool visibleOnly)
        {
            List<ModelDoc2> openDocuments = new List<ModelDoc2>();

            if (swApp.GetDocumentCount() == 0) return openDocuments;

            foreach (ModelDoc2 swModel in swApp.GetDocuments())
            {
                if (visibleOnly)
                {
                    if (swModel.Visible) openDocuments.Add(swModel);
                }
                else
                {
                    openDocuments.Add(swModel);
                }
            }

            return openDocuments;
        }

        /// <summary>
        /// Get a list of open document pathnames in SolidWorks
        /// </summary>
        /// <param name="visibleOnly">True if you only want documents that are graphically open in SolidWorks</param>
        /// <returns>List of paths for all documents open in SolidWorks</returns>
        public List<string> GetOpenDocumentPaths(bool visibleOnly)
        {
            List<string> filePaths = new List<string>();

            foreach (ModelDoc2 swModel in GetOpenDocuments(visibleOnly))
            {
                filePaths.Add(swModel.GetPathName());
            }

            return filePaths;
        }

        /// <summary>
        /// Opens a document in SolidWorks
        /// </summary>
        /// <param name="fileName">Full path of the document to open</param>
        /// <param name="configurationName">Configuration name to activate when the document is open</param>
        /// <returns>ModelDoc2 object of the file when opened</returns>
        public ModelDoc2 OpenDocument(string fileName, string configurationName)
        {
            if (!File.Exists(fileName)) return null;

            ModelDoc2 swModel = GetOpenDocument(fileName);
            if (swModel != null)
            {
                swModel.ShowConfiguration2(configurationName);
                return swModel;
            }

            swOpenDocOptions_e openOptions = swOpenDocOptions_e.swOpenDocOptions_Silent;
            int errors = 0;
            int warnings = 0;
            swModel = swApp.OpenDoc6(fileName, (int)SolidWorksDocumentTypes.GetDocumentType(fileName), (int)openOptions, configurationName, ref errors, ref warnings);

            swFileLoadError_e swErrors = (swFileLoadError_e)errors;
            swFileLoadWarning_e swWarnings = (swFileLoadWarning_e)warnings;

            return swModel;
        }

        /// <summary>
        /// Saves a ModelDoc2 object in SolidWorks
        /// </summary>
        /// <param name="swModel">ModelDoc2 object to save</param>
        /// <param name="rebuild">True to rebuild the document before saving</param>
        /// <param name="close">True to close the document after saving</param>
        public void SaveDocument(ModelDoc2 swModel, bool rebuild = true, bool close = true)
        {
            if (rebuild) swModel.ForceRebuild3(true);

            swSaveAsOptions_e options = swSaveAsOptions_e.swSaveAsOptions_Silent;
            int errors = 0;
            int warnings = 0;

            bool saved = swModel.Save3((int)options, ref errors, ref warnings);

            swFileSaveError_e swErrors = (swFileSaveError_e)errors;
            swFileSaveWarning_e swWarnings = (swFileSaveWarning_e)warnings;

            if (close) swApp.CloseDoc(swModel.GetPathName());
        }

        #endregion

        #region Version Properties

        /// <summary>
        /// Adds a SHA 256 hash to a custom property specifying the options selected in this application
        /// </summary>
        /// <param name="swModel">ModelDoc2 file to add the property string to</param>
        /// <param name="configurationName">Configuration name to apply the string to</param>
        public void AddVersionProperty(ModelDoc2 swModel, string configurationName)
        {
            CustomPropertyManager swCustomProperties = swModel.Extension.CustomPropertyManager[configurationName];

            string versionKey = VersionKey;

            swCustomProperties.Add3(VersionProperty, (int)swCustomInfoType_e.swCustomInfoText, versionKey, (int)swCustomPropertyAddOption_e.swCustomPropertyOnlyIfNew);
            swCustomProperties.Set2(VersionProperty, versionKey);
        }

        public bool CheckVersionMatches(ModelDoc2 swModel, string configurationName)
        {
            string value;
            string resolvedValue;
            bool wasResolved;

            CustomPropertyManager swCustomProperties = swModel.Extension.CustomPropertyManager[configurationName];

            swCustomProperties.Get5(VersionProperty, false, out value, out resolvedValue, out wasResolved);

            return value == VersionKey;
        }

        #endregion

        #region Processed

        private void AddProcessed(string fileName, string configurationName)
        {
            if (processedDocuments.ContainsKey(fileName))
            {
                if (!processedDocuments[fileName].Contains(configurationName)) processedDocuments[fileName].Add(configurationName);
            }
            else
            {
                processedDocuments.Add(fileName, new List<string>() { configurationName });
            }
        }

        private bool CheckIfProcessed(string filename, string configurationName)
        {
            if (!processedDocuments.ContainsKey(filename)) return false;
            return processedDocuments[filename].Contains(configurationName);
        }

        #endregion

    }
}
