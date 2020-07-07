// <copyright file="UpdateDocumentsViewModel.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using JSR.BaseClassLibrary;
using JSR.NumberGenerator;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Controller logic for Update Documents Addin.
    /// </summary>
    public class UpdateDocumentsViewModel : BaseClass
    {
        private const string VersionProperty = "VersionInfo";

        private readonly SldWorks swApp;

        private static readonly List<string> ExcludedFeatureTypes = new List<string>() { "HistoryFolder", "FavoriteFolder", "SensorFolder", "DocsFolder", "DetailCabinet", "CommentsFolder", "EqnFolder", "Reference", "MateGroup", "MateUpdatePoint", "SolidBodyFolder", "SurfaceBodyFolder", "MaterialFolder", "EnvFolder", "InContextFeatHolder" };

        private Settings settings = new Settings();

        private List<string> processedDocuments = new List<string>();
        private List<string> openDocuments = new List<string>();

        private DelegateCommand updateActiveDocumentsCommand;
        private DelegateCommand resetSettingsCommand;

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDocumentsViewModel"/> class.
        /// This Constructor is only used for design time purposes and should NOT be used for run-time creation.
        /// </summary>
        public UpdateDocumentsViewModel()
        {
            settings = Settings.Load();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDocumentsViewModel"/> class.
        /// This is the required runtime Constructor for this class.
        /// </summary>
        /// <param name="swApp">SolidWorks Application instance.</param>
        public UpdateDocumentsViewModel(SldWorks swApp) : base()
        {
            this.swApp = swApp;
        }

        /// <summary>
        /// Gets the Update Active Documents command.
        /// </summary>
        public DelegateCommand UpdateActiveDocumentsCommand
        {
            get { return updateActiveDocumentsCommand ?? (updateActiveDocumentsCommand = new DelegateCommand(UpdateActiveDocuments)); }
        }

        /// <summary>
        /// Gets the Reset Settings Command.
        /// </summary>
        public DelegateCommand ResetSettingsCommand
        {
            get { return resetSettingsCommand ?? (resetSettingsCommand = new DelegateCommand(SettingsControls.ResetSettings)); }
        }

        /// <summary>
        /// Opens a document in SolidWorks.
        /// </summary>
        /// <param name="fileName">Full path of the document to open.</param>
        /// <returns>SolidWorks document object of the file when opened.</returns>
        public ModelDoc2 OpenDocument(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }

            foreach (ModelDoc2 openModelDoc in swApp.GetDocuments())
            {
                if (openModelDoc.GetPathName().Equals(fileName, System.StringComparison.CurrentCultureIgnoreCase))
                {
                    return openModelDoc;
                }
            }

            swOpenDocOptions_e openOptions = swOpenDocOptions_e.swOpenDocOptions_Silent;
            int errors = 0;
            int warnings = 0;

            ModelDoc2 swModel = swApp.OpenDoc6(fileName, (int)SolidWorksDocumentTypes.GetDocumentType(fileName), (int)openOptions, string.Empty, ref errors, ref warnings);

            return swModel;
        }

        /// <summary>
        /// Saves a SolidWorks document object.
        /// </summary>
        /// <param name="swModel">SolidWorks document object to save.</param>
        /// <param name="rebuild">True to rebuild the document before saving.</param>
        /// <param name="close">True to close the document after saving.</param>
        public void SaveDocument(ModelDoc2 swModel, bool rebuild = true, bool close = true)
        {
            if (swModel is null)
            {
                return;
            }

            if (rebuild)
            {
                _ = swModel.ForceRebuild3(true);
            }

            swSaveAsOptions_e options = swSaveAsOptions_e.swSaveAsOptions_Silent;
            int errors = 0;
            int warnings = 0;

            _ = swModel.Save3((int)options, ref errors, ref warnings);

            if (close)
            {
                swApp.CloseDoc(swModel.GetPathName());
            }
        }

        /// <summary>
        /// This Method does the bulk of the work updating a ModelDoc2 Object based on application settings.
        /// </summary>
        /// <param name="swModel">ModelDoc2 document to update.</param>
        public void UpdateModel(ModelDoc2 swModel)
        {
            if (swModel is null)
            {
                return;
            }

            if (swModel.IsOpenedReadOnly())
            {
                return;
            }

            string pathName = swModel.GetPathName();

            if (processedDocuments.Contains(pathName))
            {
                return;
            }

            swDocumentTypes_e docType = (swDocumentTypes_e)swModel.GetType();
            if (docType != swDocumentTypes_e.swDocPART && docType != swDocumentTypes_e.swDocASSEMBLY)
            {
                return;
            }

            if (!Properties.Settings.Default.UpdateAllFiles && !openDocuments.Contains(pathName) && CheckVersionIsCurrent(swModel))
            {
                return;
            }

            ActivateDocument(pathName);

            // TODO: This needs to be added as an option.
            swModel.FeatureManager.EditFreeze2((int)swMoveFreezeBarTo_e.swMoveFreezeBarToTop, string.Empty, true, true);

            UpdateModelItems(swModel);

            UpdateConfigurations(swModel);

            swModel.ShowNamedView2("*Isometric", 7);
            swModel.ViewZoomtofit2();

            AddVersionkey(swModel);

            if (!processedDocuments.Contains(pathName))
            {
                processedDocuments.Add(pathName);
            }

            SaveDocument(swModel, true, !openDocuments.Contains(pathName));
        }

        /// <summary>
        /// Updates a model using a given filename using the application settings.
        /// </summary>
        /// <param name="fileName">Full path of the file to update.</param>
        public void UpdateModel(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return;
            }

            FileInfo fi = new FileInfo(fileName);
            if (fi.IsReadOnly)
            {
                return;
            }

            UpdateModel(OpenDocument(fileName));
        }

        /// <summary>
        /// Activates a specific document in SolidWorks.
        /// </summary>
        /// <param name="fileName">Full pathname of the SolidWorks document to activate.</param>
        /// <returns>ModelDoc2 Object of the activated Document.</returns>
        public ModelDoc2 ActivateDocument(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }

            int errors = 0;
            ModelDoc2 swModel = swApp.ActivateDoc3(fileName, true, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc, ref errors);

            return swModel;
        }

        /// <summary>
        /// Adds a set of pre-defined Custom Properties to the Document and / or Configuration of the SolidWorks Model.
        /// </summary>
        /// <param name="swModel">SolidWorks Model to add Custom Properties to.</param>
        /// <param name="configurationName">Configuration to add SolidWorks Custom Properties to. If an empty string, only Document Specific properties will be added.</param>
        private static void CheckToAddNumber(ModelDoc2 swModel, string configurationName)
        {
            if (!Properties.Settings.Default.AddNumberProperty)
            {
                return;
            }

            CustomPropertyManager swCustomPropertyManager = swModel.Extension.CustomPropertyManager[configurationName];
            swCustomPropertyManager.Get5(Properties.Settings.Default.NumberPropertyField, true, out string number, out _, out _);

            if (string.IsNullOrEmpty(number))
            {
                number = SerialNumber.GetSerialNumber();

                swCustomPropertyManager.Add3(Properties.Settings.Default.NumberPropertyField, (int)swCustomInfoType_e.swCustomInfoText, number, (int)swCustomPropertyAddOption_e.swCustomPropertyOnlyIfNew);
                swCustomPropertyManager.Set2(Properties.Settings.Default.NumberPropertyField, number);
            }
        }

        /// <summary>
        /// Adds a version key based on the settings to the Model Document.
        /// </summary>
        /// <param name="swModel">Model Document to add version key to.</param>
        private void AddVersionkey(ModelDoc2 swModel)
        {
            CustomPropertyManager swCustomPropertyManager = swModel.Extension.CustomPropertyManager[string.Empty];

            string version = SettingsControls.GetUpdateKey(swApp.GetLatestSupportedFileVersion());

            swCustomPropertyManager.Add3(VersionProperty, (int)swCustomInfoType_e.swCustomInfoText, version, (int)swCustomPropertyAddOption_e.swCustomPropertyOnlyIfNew);
            swCustomPropertyManager.Set2(VersionProperty, version);
        }

        /// <summary>
        /// Checks if a Document or Configuration has been updated using the application settings.
        /// </summary>
        /// <param name="swModel">SolidWorks model to check.</param>
        /// <returns>True if the Document or Configuration has been updated, false otherwise.</returns>
        private bool CheckVersionIsCurrent(ModelDoc2 swModel)
        {
            CustomPropertyManager swCustomPropertyManager = swModel.Extension.CustomPropertyManager[string.Empty];

            swCustomPropertyManager.Get5(VersionProperty, false, out string value, out _, out _);

            return value == SettingsControls.GetUpdateKey(swApp.GetLatestSupportedFileVersion());
        }

        /// <summary>
        /// Removes Appearances from the Bodies and Faces of the Part Document.
        /// </summary>
        /// <param name="swPart">Part Document to remove the appearances from.</param>
        /// <param name="configurationName">Name of the configuration to remove the appearances from.</param>
        private static void RemoveAppearancesFromBodiesAndFaces(PartDoc swPart, string configurationName)
        {
            if (swPart is null)
            {
                return;
            }

            var bodies = swPart.GetBodies2((int)swBodyType_e.swAllBodies, false);

            if (bodies is null)
            {
                return;
            }

            foreach (Body2 swBody in bodies)
            {
                if (Properties.Settings.Default.RemoveAppearancesFromBodies)
                {
                    swBody.RemoveMaterialProperty((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                    swBody.RemoveTexture(configurationName);
                }

                if (Properties.Settings.Default.RemoveAppearancesFromFaces && swBody.GetFaceCount() > 0)
                {
                    foreach (Face2 swFace in swBody.GetFaces())
                    {
                        swFace.RemoveMaterialProperty2((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                        swFace.RemoveTexture2(configurationName);
                    }
                }
            }
        }

        /// <summary>
        /// Toggles the visibility of a SolidWorks Feature.
        /// </summary>
        /// <param name="swFeature">Feature to toggle.</param>
        /// <param name="swModel">Model the feature is contained within.</param>
        /// <param name="visible">True if the feature should be visibile, false if it should be hidden.</param>
        private static void ToggleReferenceFeatureVisibility(Feature swFeature, ModelDoc2 swModel, bool visible)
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

        /// <summary>
        /// Update all of the active documents in SolidWorks.
        /// </summary>
        private void UpdateActiveDocuments()
        {
            if (swApp.GetDocumentCount() == 0)
            {
                return;
            }

            processedDocuments = new List<string>();
            openDocuments = new List<string>();

            foreach (ModelDoc2 swModel in swApp.GetDocuments())
            {
                if (swModel.Visible)
                {
                    openDocuments.Add(swModel.GetPathName());
                }
            }

            foreach (string fileName in openDocuments)
            {
                UpdateModel(fileName);
            }
        }

        /// <summary>
        /// Updates the Components in an Assembly document.
        /// </summary>
        /// <param name="swAssembly">SolidWorks Assembly Document.</param>
        /// <param name="configurationName">Name of the configuration of the assembly to update the components from.</param>
        private void UpdateAssemblyComponents(AssemblyDoc swAssembly, string configurationName)
        {
            swAssembly.ResolveAllLightWeightComponents(true);

            if (swAssembly.GetComponentCount(true) == 0)
            {
                return;
            }

            foreach (Component2 swComponent in swAssembly.GetComponents(true))
            {
                if (Properties.Settings.Default.RemoveAppearancesFromAssemblyComponents)
                {
                    swComponent.RemoveMaterialProperty2((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                    swComponent.RemoveTexture(configurationName);
                }

                if (processedDocuments.Contains(swComponent.GetPathName()))
                {
                    continue;
                }

                if (swComponent.GetModelDoc2() == null)
                {
                    if (Properties.Settings.Default.UpdateSuppressedComponents)
                    {
                        UpdateModel(swComponent.GetPathName());
                    }
                }
                else
                {
                    UpdateModel(swComponent.GetModelDoc2());
                }
            }
        }

        /// <summary>
        /// Update the display of Feature Manager items.
        /// </summary>
        /// <param name="swModel">Model to update.</param>
        private static void UpdateFeatureManagerDisplay(ModelDoc2 swModel)
        {
            if (Properties.Settings.Default.ChangeFeatureManagerWidth)
            {
                swModel.SetFeatureManagerWidth(Properties.Settings.Default.FeatureManagerWidth);
            }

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
        }

        /// <summary>
        /// Configures the display of Annotation Items.
        /// These configurations happen at the document level.
        /// </summary>
        /// <param name="swModel">SolidWorks Document to update.</param>
        private static void UpdateAnnotationDisplayItems(ModelDoc2 swModel)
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

            switch (Properties.Settings.Default.DisplayAnnotations)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAnnotations, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAnnotations, 0, false);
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

            // Visibility of Cosmetic Threads needs to be switched when Toggling Feature Manager Tree Items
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

            if (Properties.Settings.Default.ChangeDraftingStandard && File.Exists(Properties.Settings.Default.DraftingStandardFile))
            {
                swModel.Extension.LoadDraftingStandard(Properties.Settings.Default.DraftingStandardFile);
            }
        }

        /// <summary>
        /// Update a Configuration from a Model Document.
        /// </summary>
        /// <param name="swModel">Model Document that contains the Configuration to update.</param>
        /// <param name="configurationName">Name of the Configuration to update.</param>
        private void UpdateConfiguration(ModelDoc2 swModel, string configurationName)
        {
            swModel.ShowConfiguration2(configurationName);

            if (swModel.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY && Properties.Settings.Default.UpdateComponents)
            {
                UpdateAssemblyComponents((AssemblyDoc)swModel, configurationName);
            }

            UpdateFeatures(swModel);
            UpdateSceneFile(swModel);

            if (Properties.Settings.Default.RemoveAppearancesFromDocument)
            {
                swModel.Extension.RemoveMaterialProperty((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                swModel.Extension.RemoveTexture2(configurationName);
            }

            if (swModel.GetType() == (int)swDocumentTypes_e.swDocPART && (Properties.Settings.Default.RemoveAppearancesFromBodies || Properties.Settings.Default.RemoveAppearancesFromFaces))
            {
                RemoveAppearancesFromBodiesAndFaces((PartDoc)swModel, configurationName);
            }

            CheckToAddNumber(swModel, configurationName);

            swModel.EditRebuild3();
        }

        /// <summary>
        /// Update all of the Configurations within a Model Document.
        /// </summary>
        /// <param name="swModel">Model Document to update configuration from.</param>
        private void UpdateConfigurations(ModelDoc2 swModel)
        {
            if (swModel.GetConfigurationCount() == 0)
            {
                return;
            }

            string activeConfiguration = swModel.ConfigurationManager.ActiveConfiguration.Name;

            List<string> speedPakConfigurations = new List<string>();

            foreach (string configurationName in swModel.GetConfigurationNames())
            {
                Configuration swConfiguration = swModel.GetConfigurationByName(configurationName);

                if (swConfiguration.IsSpeedPak())
                {
                    speedPakConfigurations.Add(configurationName);
                }
                else
                {
                    UpdateConfiguration(swModel, configurationName);
                }
            }

            foreach (string configurationName in speedPakConfigurations)
            {
                UpdateSpeedPakConfiguration(swModel, configurationName);
            }

            swModel.ShowConfiguration2(activeConfiguration);
        }

        /// <summary>
        /// Configures the display of graphical control items like lights and the view.
        /// </summary>
        /// <param name="swModel">SolidWorks document to configure.</param>
        private static void UpdateDisplayItems(ModelDoc2 swModel)
        {
            // if the option to change the display style is enabled
            if (Properties.Settings.Default.ChangeDisplayStyle)
            {
                // change it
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

        /// <summary>
        /// Configures the visibiliy of Features.
        /// </summary>
        /// <param name="swFeature">Feature to configure.</param>
        /// <param name="swModel">SolidWorks model to configure.</param>
        private static void UpdateFeature(Feature swFeature, ModelDoc2 swModel)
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

                swFeature.RemoveMaterialProperty2((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                swFeature.RemoveTexture(false, configurationName);
            }
        }

        /// <summary>
        /// Configures the display of each feature in the document.
        /// </summary>
        /// <param name="swModel">SolidWorks document to configure.</param>
        private void UpdateFeatures(ModelDoc2 swModel)
        {
            FeatureManager swFeatureManager = swModel.FeatureManager;
            UpdateTreeItem(swFeatureManager.GetFeatureTreeRootItem(), swModel);
        }

        /// <summary>
        /// Update the Model specific items in a Model Document.
        /// </summary>
        /// <param name="swModel">Model Document to update Model Items.</param>
        private static void UpdateModelItems(ModelDoc2 swModel)
        {
            switch (Properties.Settings.Default.HideAllTypes)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swViewDisplayHideAllTypes, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swViewDisplayHideAllTypes, false);
                    break;
            }

            UpdateReferenceGeometryDisplayItems(swModel);
            UpdateModelGeometryDisplayItems(swModel);
            UpdateFeatureManagerDisplay(swModel);
            UpdateAnnotationDisplayItems(swModel);
            UpdateDisplayItems(swModel);

            if (Properties.Settings.Default.ChangeConfigurationSorting)
            {
                swModel.ConfigurationManager.SortConfigurationTree(Properties.Settings.Default.ConfigurationSorting);
            }

            CheckToAddNumber(swModel, string.Empty);
        }

        /// <summary>
        /// Configures the display of Model Geometry.
        /// These settings are controlled at the document level.
        /// </summary>
        /// <param name="swModel">SolidWorks document to update Model Geometry.</param>
        private static void UpdateModelGeometryDisplayItems(ModelDoc2 swModel)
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

        /// <summary>
        /// Controls the display of a variety of reference geometry. This is all controlled at the document level.
        /// </summary>
        /// <param name="swModel">SolidWorks document to update the display parameters.</param>
        private static void UpdateReferenceGeometryDisplayItems(ModelDoc2 swModel)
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

            switch (Properties.Settings.Default.DisplayPlanes)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayPlanes, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayPlanes, 0, false);
                    break;
            }

            // Visibility of individual Planes is switched with UpdateFeatureManagerTree
            switch (Properties.Settings.Default.DisplayAxis)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAxes, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAxes, 0, false);
                    break;
            }

            // Visibility of individual Axis is switched with UpdateFeatureManagerTree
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

            // Visibility of individual Coordinate Systems is switched with UpdateFeatureManagerTree
            switch (Properties.Settings.Default.DisplayReferencePoints)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayReferencePoints2, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayReferencePoints2, 0, false);
                    break;
            }

            // Visibility of individual ReferencePoints is switched with UpdateFeatureManagerTree
            switch (Properties.Settings.Default.DisplayRoutingPoints)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayRoutePoints, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModel.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayRoutePoints, 0, false);
                    break;
            }

            // Visibility of individual Route Points is switched with UpdateFeatureManagerTree
        }

        /// <summary>
        /// Updates the scene information in a SolidWorks document.
        /// This is unique per Display State, which means unique per Configuration.
        /// </summary>
        /// <param name="swModel">SolidWorks Document to update.</param>
        private static void UpdateSceneFile(ModelDoc2 swModel)
        {
            // turn the option off to keep lights when scene changes for all lights in this model
            for (int i = 0; i < swModel.GetLightSourceCount(); i++)
            {
                swModel.Extension.SetKeepLightInRenderScene(i, false);
            }

            // if a new scene has been specified, replace it with the specified scene
            if (Properties.Settings.Default.ChangeScene && File.Exists(Properties.Settings.Default.SceneFile))
            {
                swModel.Extension.InsertScene(Properties.Settings.Default.SceneFile);
            }
        }

        /// <summary>
        /// Update a SpeedPak Configuration.
        /// </summary>
        /// <param name="swModel">Model Document containing the SpeedPak configuration.</param>
        /// <param name="configuration">Name of the SpeedPak configuration.</param>
        private static void UpdateSpeedPakConfiguration(ModelDoc2 swModel, string configuration)
        {
            Configuration swConfiguration = swModel.GetConfigurationByName(configuration);

            if (swConfiguration is null || !swConfiguration.IsSpeedPak())
            {
                return;
            }

            swModel.ShowConfiguration2(configuration);

            CheckToAddNumber(swModel, configuration);
            swModel.EditRebuild3();
            swConfiguration.UpdateSpeedPak();
        }

        /// <summary>
        /// Configures the display of each feature in the document.
        /// </summary>
        /// <param name="swTreeItem">Tree Item.</param>
        /// <param name="swModel">SolidWorks document to configure.</param>
        private void UpdateTreeItem(TreeControlItem swTreeItem, ModelDoc2 swModel)
        {
            if (swTreeItem is null)
            {
                return;
            }

            switch ((swTreeControlItemType_e)swTreeItem.ObjectType)
            {
                case swTreeControlItemType_e.swFeatureManagerItem_Unsupported:
                    UpdateTreeItem(swTreeItem.GetFirstChild(), swModel);
                    break;
                case swTreeControlItemType_e.swFeatureManagerItem_Feature:
                    Feature swFeature = (Feature)swTreeItem.Object;

                    if (ExcludedFeatureTypes.Contains(swFeature.GetTypeName2()))
                    {
                        UpdateTreeItem(swTreeItem.GetFirstChild(), swModel);
                    }

                    UpdateFeature(swFeature, swModel);
                    break;
            }

            swTreeItem.Expanded = false;
            UpdateTreeItem(swTreeItem.GetNext(), swModel);
        }
    }
}
