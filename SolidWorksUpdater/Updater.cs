using BaseObjects;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksConnectionTools;
using System.Collections.Generic;
using System.IO;

namespace SolidWorksUpdater
{
    public class Updater : NotifyableMessenger
    {

        #region Constructors

        public Updater(SldWorks swApp)
        {
            swConnector = new SolidWorksConnector(swApp);
            Options = new UpdateOptions();
        }

        public Updater(SolidWorksConnector swConnector)
        {
            this.swConnector = swConnector;
            Options = new UpdateOptions();
        }

        public Updater(SldWorks swApp, UpdateOptions options)
        {
            swConnector = new SolidWorksConnector(swApp);
            Options = options;
        }

        public Updater(SolidWorksConnector swConnector, UpdateOptions options)
        {
            this.swConnector = swConnector;
            Options = options;
        }

        #endregion

        #region Fields

        SolidWorksConnector swConnector;
        UpdateOptions options;

        const string VersionProperty = "VersionInfo";

        static readonly List<string> excludedFeatureTypes = new List<string>() { "HistoryFolder", "FavoriteFolder", "SensorFolder", "DocsFolder", "DetailCabinet", "CommentsFolder", "EqnFolder", "Reference", "MateGroup", "MateUpdatePoint", "SolidBodyFolder", "SurfaceBodyFolder", "MaterialFolder", "EnvFolder", "InContextFeatHolder" };

        #endregion

        #region Properties

        public UpdateOptions Options
        {
            get { return options; }
            set { SetValue(value, ref options); }
        }

        #endregion

        #region Custom Property Version Info

        public void AddVersionProperty(ModelDoc2 swModel, string configurationName)
        {
            AddVersionProperty(swModel, configurationName, VersionProperty, options.GetOptionsKey(swConnector.Version));
        }

        public static void AddVersionProperty(ModelDoc2 swModel, string configurationName, string propertyToStoreVersion, string optionsKey)
        {
            CustomPropertyManager swCustomProperties = swModel.Extension.CustomPropertyManager[configurationName];

            swCustomProperties.Add3(propertyToStoreVersion, (int)swCustomInfoType_e.swCustomInfoText, optionsKey, (int)swCustomPropertyAddOption_e.swCustomPropertyOnlyIfNew);
            swCustomProperties.Set2(propertyToStoreVersion, optionsKey);
        }

        public bool GetVersionPropertyMatches(ModelDoc2 swModel, string configurationName)
        {
            return GetVersionPropertyMatches(swModel, configurationName, VersionProperty, options.GetOptionsKey(swConnector.Version));
        }

        public static bool GetVersionPropertyMatches(ModelDoc2 swModel, string configurationName, string propertyWithVersion, string optionsKey)
        {
            string value;
            string resolvedValue;
            bool wasResolved;

            CustomPropertyManager swCustomProperties = swModel.Extension.CustomPropertyManager[configurationName];

            swCustomProperties.Get5(propertyWithVersion, false, out value, out resolvedValue, out wasResolved);

            return value == optionsKey;
        }

        #endregion

        #region UpdateTools

        public bool CheckToUpdateConfiguration(ModelDoc2 swModel, string configurationName)
        {
            return !GetVersionPropertyMatches(swModel, configurationName);
        }

        public bool CheckToUpdateModel(ModelDoc2 swModel)
        {
            if (swModel == null) return false;

            if (swModel.IsOpenedReadOnly()) swModel.SetReadOnlyState(false);
            if (swModel.IsOpenedReadOnly()) return false;

            foreach (string configurationName in swModel.GetConfigurationNames())
            {
                if (!CheckToUpdateConfiguration(swModel, configurationName)) return false;
            }

            return true;
        }

        public bool CheckToUpdateModel(ModelDoc2 swModel, string configurationName)
        {
            if (swModel == null) return false;

            if (swModel.IsOpenedReadOnly()) swModel.SetReadOnlyState(false);
            if (swModel.IsOpenedReadOnly()) return false;

            return CheckToUpdateConfiguration(swModel, configurationName);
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
                if (options.RemoveAppearancesFromBodies)
                {
                    swBody.RemoveMaterialProperty((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                    swBody.RemoveTexture(configurationName);
                }

                if (options.RemoveAppearancesFromFaces) RemoveAppearancesFromFaces(swBody, configurationName);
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

        private void UpdateConfiguration(ModelDoc2 swModel, string configurationName)
        {
            //switch to the specified configuration
            if (swModel.ConfigurationManager.ActiveConfiguration.Name != configurationName) swModel.ShowConfiguration2(configurationName);

            //Update all features in the tree in regards to their display and appearances
            UpdateFeatures(swModel);

            //appearances, features, scenes
            if (options.RemoveAppearancesFromDocuments)
            {
                swModel.Extension.RemoveMaterialProperty((int)GetConfigurationOption(configurationName), configurationName);
                swModel.Extension.RemoveTexture2(configurationName);
            }

            if (swModel.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY && options.RemoveAppearancesFromAssemblyComponents && !((Configuration)swModel.GetConfigurationByName(configurationName)).IsSpeedPak())
            {
                RemoveAppearancesFromComponents((AssemblyDoc)swModel, configurationName);
            }
            else if (swModel.GetType() == (int)swDocumentTypes_e.swDocPART && (options.RemoveAppearancesFromBodies || options.RemoveAppearancesFromFaces))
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
            switch (options.AlwaysDisplayTextSameSize)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTextAtSameSizeAlways, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTextAtSameSizeAlways, 0, false);
                    break;
            }

            switch (options.AnnotationsUseAssemblySettings)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAnnotationsUseAssemblySettings, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAnnotationsUseAssemblySettings, 0, false);
                    break;
            }

            switch (options.ShowDimensionNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swShowDimensionNames, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swShowDimensionNames, 0, false);
                    break;
            }

            switch (options.ShowFeatureDimensions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayFeatureDimensions, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayFeatureDimensions, 0, false);
                    break;
            }

            switch (options.ShowDimXpertDimensions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayDimXpertDimensions, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayDimXpertDimensions, 0, false);
                    break;
            }

            //Visibility of Cosmetic Threads needs to be switched when Toggling Feature Manager Tree Items

            switch (options.DisplayCosmeticThreads)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCosmeticThreads, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCosmeticThreads, 0, false);
                    break;
            }

            switch (options.DisplayShadedCosmeticThreads)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayShadedCosmeticThreads, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayShadedCosmeticThreads, 0, false);
                    break;
            }

            if (options.ChangeDraftingStandard && File.Exists(options.DraftingStandardFile)) swModel.Extension.LoadDraftingStandard(options.DraftingStandardFile);
        }

        private void UpdateFeature(Feature swFeature, ModelDoc2 swModel)
        {
            switch (swFeature.GetTypeName2())
            {
                case "OriginProfileFeature":
                    switch (options.ShowOrigins)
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
                    switch (options.ShowPlanes)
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
                    switch (options.ShowAxis)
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
                    switch (options.ShowCoordinateSystems)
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
                    switch (options.ShowReferencePoints)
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
                    switch (options.ShowRoutingPoints)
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
                    switch (options.ShowSketches)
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
                    switch (options.ShowCurves)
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
                    switch (options.ShowCosmeticThreads)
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

            if (options.RemoveAppearancesFromFeatures)
            {
                string configurationName = swModel.ConfigurationManager.ActiveConfiguration.Name;

                swFeature.RemoveMaterialProperty2((int)GetConfigurationOption(configurationName), configurationName);
                swFeature.RemoveTexture(false, configurationName);
            }
        }

        private void UpdateFeatureManagerDisplay(ModelDoc2 swModel)
        {
            if (options.ChangeFeatureManagerWidth) swModel.SetFeatureManagerWidth(options.FeatureManagerWidth);

            FeatureManager swFeatureManager = swModel.FeatureManager;

            switch (options.ShowFeatureNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowFeatureName = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowFeatureName = false;
                    break;
            }

            switch (options.ShowFeatureDescriptions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowFeatureDescription = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowFeatureDescription = false;
                    break;
            }

            switch (options.GroupComponentsInFeatureManager)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.GroupComponentInstances = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.GroupComponentInstances = false;
                    break;
            }

            switch (options.ShowComponentNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowComponentNames = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowComponentNames = false;
                    break;
            }

            switch (options.ShowComponentDescriptions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowComponentDescriptions = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowComponentDescriptions = false;
                    break;
            }

            switch (options.ShowComponentConfigurationNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowComponentConfigurationNames = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowComponentConfigurationNames = false;
                    break;
            }

            switch (options.ShowComponentConfigurationDescriptions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowComponentConfigurationDescriptions = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowComponentConfigurationDescriptions = false;
                    break;
            }

            switch (options.ShowDisplayStateNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowDisplayStateNames = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowDisplayStateNames = false;
                    break;
            }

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

                    if (excludedFeatureTypes.Contains(swFeature.GetTypeName2())) UpdateFeatures(swTreeItem.GetFirstChild(), swModel);

                    UpdateFeature(swFeature, swModel);
                    break;
            }

            swTreeItem.Expanded = false;
            UpdateFeatures(swTreeItem.GetNext(), swModel);
        }

        public bool UpdateModel(ModelDoc2 swModel, string configurationName)
        {
            if (swModel == null) return false;

            if (swModel.IsOpenedReadOnly()) swModel.SetReadOnlyState(false);
            if (swModel.IsOpenedReadOnly()) return false;

            swModel = swConnector.ActivateDocument(swModel);

            List<string> configurationNames = new List<string>(swModel.GetConfigurationNames());

            if (!configurationNames.Contains(configurationName)) configurationName = swModel.ConfigurationManager.ActiveConfiguration.Name;
            swModel.ShowConfiguration2(configurationName);

            //notify that the update process has started for this document
            Message = string.Format("Updating {0}", Path.GetFileNameWithoutExtension(swModel.GetPathName()));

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

            return true;
        }

        private void UpdateModelGeometryDisplay(ModelDoc2 swModel)
        {
            switch (options.DisplaySketches)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplaySketches, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplaySketches, 0, false);
                    break;
            }

            switch (options.DisplaySketchRelationships)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swViewSketchRelations, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swViewSketchRelations, 0, false);
                    break;
            }

            switch (options.DisplayCurves)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCurves, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCurves, 0, false);
                    break;
            }

            switch (options.DisplayLiveSectionPlanes)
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
            switch (options.DisplayOrigins)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayOrigins, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayOrigins, 0, false);
                    break;
            }

            //Visibility of individual Origins is switched with UpdateFeatureManagerTree

            switch (options.DisplayPlanes)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayPlanes, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayPlanes, 0, false);
                    break;
            }

            //Visibility of individual Planes is switched with UpdateFeatureManagerTree

            switch (options.DisplayAxis)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAxes, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAxes, 0, false);
                    break;
            }

            //Visibility of individual Axis is switched with UpdateFeatureManagerTree

            switch (options.DisplayTemporaryAxis)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTemporaryAxes, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTemporaryAxes, 0, false);
                    break;
            }

            switch (options.DisplayCoordinateSystems)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCoordSystems, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCoordSystems, 0, false);
                    break;
            }

            //Visibility of individual Coordinate Systems is switched with UpdateFeatureManagerTree

            switch (options.DisplayReferencePoints)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayReferencePoints2, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayReferencePoints2, 0, false);
                    break;
            }

            //Visibility of individual ReferencePoints is switched with UpdateFeatureManagerTree

            switch (options.DisplayRoutingPoints)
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
            if (options.ChangeScene && File.Exists(options.SceneFile))
            {
                swModel.Extension.InsertScene(options.SceneFile);
            }

            //if the option to change the display style is enabled
            if (options.ChangeDisplayStyle)
            {
                //change it
                ModelView swModelView = swModel.ActiveView;
                swModelView.DisplayMode = options.DisplayStyle;

                switch (options.PerspectiveView)
                {
                    case MultipleChoiceOptionEnum.Yes:
                        swModelView.DisplayMode = 10;
                        break;
                    case MultipleChoiceOptionEnum.No:
                        swModelView.DisplayMode = 11;
                        break;
                }
            }

            switch (options.DisplayLights)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLights, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLights, 0, false);
                    break;
            }

            switch (options.DisplayCameras)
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

    }
}