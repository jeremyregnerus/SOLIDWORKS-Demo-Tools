// <copyright file="UpdateDocumentsViewModel.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows;
using DocumentTypes;
using JSR.BaseClassLibrary;
using JSR.NumberGenerator;
using JSR.Serialization;
using Microsoft.Win32;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Controller logic for Update Documents Addin.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0010:Add missing cases", Justification = "Default and missing cases not needed for 3 option choice.")]
    public class UpdateDocumentsViewModel : BaseClass
    {
        private const string VersionPropertyName = "VersionInfo";

        private static readonly List<string> ExcludedFeatureTypes = new List<string>() { "HistoryFolder", "FavoriteFolder", "SensorFolder", "DocsFolder", "DetailCabinet", "CommentsFolder", "EqnFolder", "Reference", "MateGroup", "MateUpdatePoint", "SolidBodyFolder", "SurfaceBodyFolder", "MaterialFolder", "EnvFolder", "InContextFeatHolder" };

        private static readonly string SettingsFilePath = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData), "SOLIDWORKS Demo Tools", "update documents settings.xml");
        private static readonly DataContractFileSerializer<Settings> SettingsSerializer = new DataContractFileSerializer<Settings>();

        private static List<string> errorDocuments;
        private static List<string> externalReferenceDocuments;
        private static List<string> helixDocuments;
        private static List<string> multipleConfigDocuments;
        private static List<string> openDocuments;
        private static List<string> processedDocuments;

        private DelegateCommand exportSettingsCommand;
        private DelegateCommand importSettingsCommand;
        private DelegateCommand resetSettingsCommand;
        private DelegateCommand selectDraftingStandardCommand;
        private DelegateCommand selectSceneFileCommand;
        private DelegateCommand updateDocumentsCommand;

        private Settings settings = new Settings();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDocumentsViewModel"/> class.
        /// </summary>
        public UpdateDocumentsViewModel()
        {
            LoadSettings();
        }

        /// <summary>
        /// Gets the Export Settings Command.
        /// </summary>
        public DelegateCommand ExportSettingsCommand { get => exportSettingsCommand ?? (exportSettingsCommand = new DelegateCommand(ExportSettings)); }

        /// <summary>
        /// Gets the Import Settings Command.
        /// </summary>
        public DelegateCommand ImportSettingsCommand { get => importSettingsCommand ?? (importSettingsCommand = new DelegateCommand(ImportSettings)); }

        /// <summary>
        /// Gets the Reset Settings Command.
        /// </summary>
        public DelegateCommand ResetSettingsCommand { get => resetSettingsCommand ?? (resetSettingsCommand = new DelegateCommand(ResetSettings)); }

        /// <summary>
        /// Gets the Select Drafting Standard Command.
        /// </summary>
        public DelegateCommand SelectDraftingStandardCommand { get => selectDraftingStandardCommand ?? (selectDraftingStandardCommand = new DelegateCommand(SelectDraftingStandardFile)); }

        /// <summary>
        /// Gets the Select Scene File Command.
        /// </summary>
        public DelegateCommand SelectSceneFileCommand { get => selectSceneFileCommand ?? (selectSceneFileCommand = new DelegateCommand(SelectSceneFile)); }

        /// <summary>
        /// Gets or sets the Settings for the application.
        /// </summary>
        public Settings Settings
        {
            get => settings;

            set
            {
                if (value != settings)
                {
                    if (settings != null)
                    {
                        settings.PropertyChanged -= SettingsPropertyChanged;
                    }

                    settings = value;

                    if (settings != null)
                    {
                        settings.PropertyChanged += SettingsPropertyChanged;
                    }

                    NotifyPropertyChanged(nameof(Settings));
                }
            }
        }

        /// <summary>
        /// Gets the Update Active Documents command.
        /// </summary>
        public DelegateCommand UpdateDocumentsCommand { get => updateDocumentsCommand ?? (updateDocumentsCommand = new DelegateCommand(UpdateActiveDocuments)); }

        /// <summary>
        /// Activates a specific document in SolidWorks.
        /// </summary>
        /// <param name="fileName">Full pathname of the SolidWorks document to activate.</param>
        /// <returns>ModelDoc2 Object of the activated Document.</returns>
        private static ModelDoc2 ActivateDocument(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }

            int errors = 0;
            ModelDoc2 swModel = AddIn.SolidWorks.ActivateDoc3(fileName, true, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc, ref errors);

            return swModel;
        }

        /// <summary>
        /// Opens a file in SolidWorks.
        /// </summary>
        /// <param name="fileName">Full path of the file to open.</param>
        /// <returns>SolidWorks document object of the file when opened.</returns>
        private static ModelDoc2 OpenDocument(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }

            foreach (ModelDoc2 openModelDoc in AddIn.SolidWorks.GetDocuments())
            {
                if (openModelDoc.GetPathName().Equals(fileName, StringComparison.OrdinalIgnoreCase))
                {
                    return openModelDoc;
                }
            }

            swOpenDocOptions_e openOptions = swOpenDocOptions_e.swOpenDocOptions_Silent;
            int errors = 0;
            int warnings = 0;

            return AddIn.SolidWorks.OpenDoc6(fileName, (int)SolidWorksDocumentTypes.GetSolidWorksDocumentType(Path.GetExtension(fileName)), (int)openOptions, string.Empty, ref errors, ref warnings);
        }

        /// <summary>
        /// Saves a SolidWorks file.
        /// </summary>
        /// <param name="modelDoc">SolidWorks document object to save.</param>
        /// <param name="rebuild">True to rebuild the file before saving.</param>
        /// <param name="close">True to close the file after saving.</param>
        private static void SaveDocument(ModelDoc2 modelDoc, bool rebuild = true, bool close = true)
        {
            if (modelDoc is null)
            {
                return;
            }

            if (rebuild)
            {
                modelDoc.EditRebuild3();
            }

            swSaveAsOptions_e options = swSaveAsOptions_e.swSaveAsOptions_Silent;
            int errors = 0;
            int warnings = 0;

            modelDoc.Save3((int)options, ref errors, ref warnings);

            if (close)
            {
                AddIn.SolidWorks.CloseDoc(modelDoc.GetPathName());
            }
        }

        /// <summary>
        /// Toggles the visibility of a SolidWorks Feature.
        /// </summary>
        /// <param name="feature">Feature to toggle.</param>
        /// <param name="modelDoc">Model the feature is contained within.</param>
        /// <param name="visible">True if the feature should be visibile, false if it should be hidden.</param>
        private static void ToggleReferenceFeatureVisibility(Feature feature, ModelDoc2 modelDoc, bool visible)
        {
            feature.Select2(false, 0);

            if (visible)
            {
                modelDoc.UnBlankRefGeom();
            }
            else
            {
                modelDoc.BlankRefGeom();
            }
        }

        /// <summary>
        /// Adds a version key based on the settings to the Model Document.
        /// </summary>
        /// <param name="modelDoc">Model Document to add version key to.</param>
        private void AddVersionkey(ModelDoc2 modelDoc)
        {
            CustomPropertyManager swCustomPropertyManager = modelDoc.Extension.CustomPropertyManager[string.Empty];

            string version = Settings.SettingsKey;

            swCustomPropertyManager.Add3(VersionPropertyName, (int)swCustomInfoType_e.swCustomInfoText, version, (int)swCustomPropertyAddOption_e.swCustomPropertyOnlyIfNew);
            swCustomPropertyManager.Set2(VersionPropertyName, version);
        }

        /// <summary>
        /// Checks if a fictitious Part Number property should be addded to the document.
        /// </summary>
        /// <param name="modelDoc">SolidWorks Model to add Custom Properties to.</param>
        /// <param name="configurationName">Configuration to add SolidWorks Custom Properties to. If an empty string, only Document Specific properties will be added.</param>
        private void CheckForNumberProperty(ModelDoc2 modelDoc, string configurationName)
        {
            if (!string.IsNullOrEmpty(Settings.PartNumberProperty))
            {
                CustomPropertyManager customPropertyManager = modelDoc.Extension.CustomPropertyManager[configurationName];

                customPropertyManager.Get5(Settings.PartNumberProperty, true, out string number, out _, out _);

                if (string.IsNullOrEmpty(number))
                {
                    number = SerialNumber.GetFormattedSerialNumber();

                    customPropertyManager.Add3(Settings.PartNumberProperty, (int)swCustomInfoType_e.swCustomInfoText, number, (int)swCustomPropertyAddOption_e.swCustomPropertyOnlyIfNew);
                    customPropertyManager.Set2(Settings.PartNumberProperty, number);
                }
            }
        }

        /// <summary>
        /// Checks if a Document or Configuration has been updated using the application settings.
        /// </summary>
        /// <param name="modelDoc">SolidWorks model to check.</param>
        /// <returns>True if the Document or Configuration has been updated, false otherwise.</returns>
        private bool CheckVersionIsCurrent(ModelDoc2 modelDoc)
        {
            modelDoc.Extension.CustomPropertyManager[string.Empty].Get5(VersionPropertyName, false, out string value, out _, out _);
            return value == Settings.SettingsKey;
        }

        /// <summary>
        /// Exports settings to an xml file.
        /// </summary>
        private void ExportSettings()
        {
            try
            {
                SaveFileDialog dialog = new SaveFileDialog() { Title = "Export Settings", Filter = "XML File|*.xml", FileName = "Update Document Settings" };

                if ((bool)dialog.ShowDialog())
                {
                    SettingsSerializer.SaveFile(Settings, dialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Export Failed", MessageBoxButton.OK);
            }
        }

        /// <summary>
        /// Imports settings from an exported xml file.
        /// </summary>
        private void ImportSettings()
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog() { Title = "Import Settings", Filter = "XML File|*.xml" };

                if ((bool)dialog.ShowDialog())
                {
                    Settings = SettingsSerializer.LoadFile(dialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}\nReloading saved settings.", "Import Failed", MessageBoxButton.OK);
                LoadSettings();
            }
        }

        /// <summary>
        /// Loads the settings for the addin.
        /// </summary>
        private void LoadSettings()
        {
            try
            {
                Settings = File.Exists(SettingsFilePath) ? SettingsSerializer.LoadFile(SettingsFilePath) : new Settings();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Settings = new Settings();
            }
        }

        /// <summary>
        /// Removes Appearances from the Bodies and Faces of the Part Document.
        /// </summary>
        /// <param name="partDoc">Part Document to remove the appearances from.</param>
        /// <param name="configurationName">Name of the configuration to remove the appearances from.</param>
        private void RemoveAppearancesFromBodiesAndFaces(PartDoc partDoc, string configurationName)
        {
            if (partDoc is null)
            {
                return;
            }

            var bodies = partDoc.GetBodies2((int)swBodyType_e.swAllBodies, false);

            if (bodies is null)
            {
                return;
            }

            foreach (Body2 swBody in bodies)
            {
                if (Settings.RemoveAppearancesFromBodies)
                {
                    swBody.RemoveMaterialProperty((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                    swBody.RemoveTexture(configurationName);
                }

                if (Settings.RemoveAppearancesFromFaces && swBody.GetFaceCount() > 0)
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
        /// Resets the settings to the defaults defined in the <see cref="UpdateDocumentsAddIn.Settings"/> class.
        /// </summary>
        private void ResetSettings()
        {
            Settings = new Settings();
            SaveSettings();
        }

        /// <summary>
        /// Saves the settings for the addin.
        /// </summary>
        private void SaveSettings()
        {
            try
            {
                if (!Directory.Exists(Path.GetDirectoryName(SettingsFilePath)))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(SettingsFilePath));
                }

                Settings.AcceptChanges();
                SettingsSerializer.SaveFile(Settings, SettingsFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Enables selecting a drafting standard file.
        /// </summary>
        private void SelectDraftingStandardFile()
        {
            OpenFileDialog dialog = new OpenFileDialog { Title = "Select Drafting Standard", Filter = "SolidWorks Drafting Standard (*.sldstd)|*.sldstd" };
            if ((bool)dialog.ShowDialog())
            {
                Settings.DraftingStandardLocation = dialog.FileName;
            }
        }

        /// <summary>
        /// Enables selecting a scene file.
        /// </summary>
        private void SelectSceneFile()
        {
            OpenFileDialog dialog = new OpenFileDialog { Title = "Select Scene File", Filter = "SolidWorks Scene (*.p2s)|*.p2s" };
            if ((bool)dialog.ShowDialog())
            {
                Settings.SceneFileLocation = dialog.FileName;
            }
        }

        /// <summary>
        /// Called whenever the settings for the document are changed.
        /// </summary>
        private void SettingsPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            SaveSettings();
        }

        /// <summary>
        /// Update all of the active documents in SolidWorks.
        /// </summary>
        private void UpdateActiveDocuments()
        {
            if (AddIn.SolidWorks.GetDocumentCount() == 0)
            {
                return;
            }

            DateTime startTime = DateTime.Now;

            openDocuments = new List<string>();
            processedDocuments = new List<string>();
            errorDocuments = new List<string>();
            helixDocuments = new List<string>();
            externalReferenceDocuments = new List<string>();
            multipleConfigDocuments = new List<string>();

            foreach (ModelDoc2 modelDoc in AddIn.SolidWorks.GetDocuments())
            {
                if (modelDoc.Visible && (modelDoc.GetType() == (int)swDocumentTypes_e.swDocPART || modelDoc.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY))
                {
                    openDocuments.Add(modelDoc.GetPathName());
                }
            }

            foreach (string fileName in openDocuments)
            {
                UpdateModel(fileName);
            }

            Reporting.GenerateReport(startTime, DateTime.Now, errorDocuments, helixDocuments, externalReferenceDocuments, multipleConfigDocuments, processedDocuments);
        }

        /// <summary>
        /// Configures the display of Annotation Items.
        /// These configurations happen at the document level.
        /// </summary>
        /// <param name="modelDoc">SolidWorks Document to update.</param>
        private void UpdateAnnotations(ModelDoc2 modelDoc)
        {
            switch (Settings.AlwaysDisplayTextSameSize)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTextAtSameSizeAlways, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTextAtSameSizeAlways, 0, false);
                    break;
            }

            switch (Settings.DisplayAnnotations)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAnnotations, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAnnotations, 0, false);
                    break;
            }

            switch (Settings.AnnotationsUseAssemblySettings)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAnnotationsUseAssemblySettings, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAnnotationsUseAssemblySettings, 0, false);
                    break;
            }

            switch (Settings.ShowDimensionNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swShowDimensionNames, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swShowDimensionNames, 0, false);
                    break;
            }

            switch (Settings.ShowFeatureDimensions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayFeatureDimensions, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayFeatureDimensions, 0, false);
                    break;
            }

            switch (Settings.ShowDimXpertDimensions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayDimXpertDimensions, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayDimXpertDimensions, 0, false);
                    break;
            }

            switch (Settings.DisplayCosmeticThreads)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCosmeticThreads, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCosmeticThreads, 0, false);
                    break;
            }

            switch (Settings.DisplayShadedCosmeticThreads)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayShadedCosmeticThreads, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayShadedCosmeticThreads, 0, false);
                    break;
            }

            if (Settings.ChangeDraftingStandard && File.Exists(Settings.DraftingStandardLocation))
            {
                modelDoc.Extension.LoadDraftingStandard(Settings.DraftingStandardLocation);
            }
        }

        /// <summary>
        /// Updates the Components in an Assembly document.
        /// </summary>
        /// <param name="assemblyDoc">SolidWorks Assembly Document.</param>
        /// <param name="configurationName">Name of the configuration of the assembly to update the components from.</param>
        private void UpdateAssemblyComponents(AssemblyDoc assemblyDoc, string configurationName)
        {
            assemblyDoc.ResolveAllLightWeightComponents(true);

            if (assemblyDoc.GetComponentCount(true) == 0)
            {
                return;
            }

            foreach (Component2 swComponent in assemblyDoc.GetComponents(true))
            {
                if (Settings.RemoveAppearancesFromAssemblyComponents)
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
                    if (Settings.UpdateSuppressedAndUloadedComponents)
                    {
                        UpdateModel(swComponent.GetPathName());
                    }
                }
                else
                {
                    UpdateModel((ModelDoc2)swComponent.GetModelDoc2());
                }
            }
        }

        /// <summary>
        /// Update a Configuration from a Model Document.
        /// </summary>
        /// <param name="modelDoc">Model Document that contains the Configuration to update.</param>
        /// <param name="configurationName">Name of the Configuration to update.</param>
        private void UpdateConfiguration(ModelDoc2 modelDoc, string configurationName)
        {
            modelDoc.ShowConfiguration2(configurationName);

            if (modelDoc.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY && Settings.UpdateAssemblyComponents)
            {
                UpdateAssemblyComponents((AssemblyDoc)modelDoc, configurationName);
            }

            UpdateFeatures(modelDoc);

            UpdateScene(modelDoc);

            if (Settings.RemoveAppearancesFromDocument)
            {
                modelDoc.Extension.RemoveMaterialProperty((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                modelDoc.Extension.RemoveTexture2(configurationName);
            }

            if (modelDoc.GetType() == (int)swDocumentTypes_e.swDocPART && (Settings.RemoveAppearancesFromBodies || Settings.RemoveAppearancesFromFaces))
            {
                RemoveAppearancesFromBodiesAndFaces((PartDoc)modelDoc, configurationName);
            }

            CheckForNumberProperty(modelDoc, configurationName);

            modelDoc.EditRebuild3();
        }

        /// <summary>
        /// Update all of the Configurations within a Model Document.
        /// </summary>
        /// <param name="modelDoc">Model Document to update configuration from.</param>
        private void UpdateConfigurations(ModelDoc2 modelDoc)
        {
            switch (modelDoc.GetConfigurationCount())
            {
                case 0:
                    return;
                case 1:
                    break;
                default:
                    if (!multipleConfigDocuments.Contains(modelDoc.GetPathName()))
                    {
                        multipleConfigDocuments.Add(modelDoc.GetPathName());
                    }

                    break;
            }

            if (Settings.ConfigurationSorting >= 0)
            {
                modelDoc.ConfigurationManager.SortConfigurationTree(Settings.ConfigurationSorting);
            }

            string activeConfiguration = modelDoc.ConfigurationManager.ActiveConfiguration.Name;

            List<string> speedPakConfigurations = new List<string>();

            foreach (string configurationName in modelDoc.GetConfigurationNames())
            {
                Configuration swConfiguration = modelDoc.GetConfigurationByName(configurationName);

                if (swConfiguration.IsSpeedPak())
                {
                    speedPakConfigurations.Add(configurationName);
                }
                else
                {
                    UpdateConfiguration(modelDoc, configurationName);
                }
            }

            foreach (string configurationName in speedPakConfigurations)
            {
                UpdateSpeedPakConfiguration(modelDoc, configurationName);
            }

            modelDoc.ShowConfiguration2(activeConfiguration);
        }

        /// <summary>
        /// Update the Model specific items in a Model Document.
        /// </summary>
        /// <param name="modelDoc">Model Document to update Model Items.</param>
        private void UpdateDocumentModelDisplay(ModelDoc2 modelDoc)
        {
            switch (Settings.HideAllTypes)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swViewDisplayHideAllTypes, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swViewDisplayHideAllTypes, false);
                    break;
            }

            switch (Settings.DisplaySketches)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplaySketches, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplaySketches, 0, false);
                    break;
            }

            switch (Settings.DisplaySketchRelationships)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swViewSketchRelations, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swViewSketchRelations, 0, false);
                    break;
            }

            switch (Settings.DisplayOrigins)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayOrigins, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayOrigins, 0, false);
                    break;
            }

            switch (Settings.DisplayAxis)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAxes, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAxes, 0, false);
                    break;
            }

            switch (Settings.DisplayTemporaryAxis)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTemporaryAxes, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTemporaryAxes, 0, false);
                    break;
            }

            switch (Settings.DisplayPlanes)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayPlanes, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayPlanes, 0, false);
                    break;
            }

            switch (Settings.DisplayLiveSectionPlanes)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLiveSections, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLiveSections, 0, false);
                    break;
            }

            switch (Settings.DisplayCurves)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCurves, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCurves, 0, false);
                    break;
            }

            switch (Settings.DisplayCoordinateSystems)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCoordSystems, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCoordSystems, 0, false);
                    break;
            }

            switch (Settings.DisplayCenterofMass)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCenterOfMassSymbol, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCenterOfMassSymbol, 0, false);
                    break;
            }

            switch (Settings.DisplayReferencePoints)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayReferencePoints2, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayReferencePoints2, 0, false);
                    break;
            }

            switch (Settings.DisplayRoutingPoints)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayRoutePoints, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayRoutePoints, 0, false);
                    break;
            }
        }

        /// <summary>
        /// Configures the visibiliy of Features.
        /// </summary>
        /// <param name="feature">Feature to configure.</param>
        /// <param name="modelDoc">SolidWorks model to configure.</param>
        private void UpdateFeature(Feature feature, ModelDoc2 modelDoc)
        {
            if (feature.ListExternalFileReferencesCount() > 0 && !externalReferenceDocuments.Contains(modelDoc.GetPathName()))
            {
                externalReferenceDocuments.Add(modelDoc.GetPathName());
            }

            switch (feature.GetTypeName2())
            {
                case "OriginProfileFeature":
                    switch (Settings.ShowOrigins)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleReferenceFeatureVisibility(feature, modelDoc, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleReferenceFeatureVisibility(feature, modelDoc, false);
                            break;
                    }

                    break;
                case "RefPlane":
                    switch (Settings.ShowPlanes)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleReferenceFeatureVisibility(feature, modelDoc, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleReferenceFeatureVisibility(feature, modelDoc, false);
                            break;
                    }

                    break;
                case "RefAxis":
                    switch (Settings.ShowAxis)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleReferenceFeatureVisibility(feature, modelDoc, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleReferenceFeatureVisibility(feature, modelDoc, false);
                            break;
                        default:
                            break;
                    }

                    break;
                case "CoordSys":
                    switch (Settings.ShowCoordinateSystems)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleReferenceFeatureVisibility(feature, modelDoc, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleReferenceFeatureVisibility(feature, modelDoc, false);
                            break;
                    }

                    break;
                case "RefPoint":
                    switch (Settings.ShowReferencePoints)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleReferenceFeatureVisibility(feature, modelDoc, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleReferenceFeatureVisibility(feature, modelDoc, false);
                            break;
                    }

                    break;
                case "RoutePoint":
                case "ConnectionPoint":
                    switch (Settings.ShowRoutingPoints)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleReferenceFeatureVisibility(feature, modelDoc, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleReferenceFeatureVisibility(feature, modelDoc, false);
                            break;
                    }

                    break;
                case "ProfileFeature":
                    feature.Select2(false, 0);
                    switch (Settings.ShowSketches)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            modelDoc.UnblankSketch();
                            break;
                        case MultipleChoiceOptionEnum.No:
                            modelDoc.BlankSketch();
                            break;
                    }

                    break;
                case "RefCurve":
                    switch (Settings.ShowCurves)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleReferenceFeatureVisibility(feature, modelDoc, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleReferenceFeatureVisibility(feature, modelDoc, false);
                            break;
                    }

                    break;
                case "CenterOfMass":
                    switch (Settings.ShowCenterOfMass)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleReferenceFeatureVisibility(feature, modelDoc, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleReferenceFeatureVisibility(feature, modelDoc, false);
                            break;
                    }

                    break;
                case "CosmeticThread":
                    feature.Select2(false, 0);
                    switch (Settings.ShowCosmeticThreads)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            modelDoc.ShowCosmeticThread();
                            break;
                        case MultipleChoiceOptionEnum.No:
                            modelDoc.HideCosmeticThread();
                            break;
                    }

                    break;
                case "Helix":
                    if (!helixDocuments.Contains(modelDoc.GetPathName()))
                    {
                        helixDocuments.Add(modelDoc.GetPathName());
                    }

                    break;
            }

            if (Settings.RemoveAppearancesFromFeatures)
            {
                string configurationName = modelDoc.ConfigurationManager.ActiveConfiguration.Name;

                feature.RemoveMaterialProperty2((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                feature.RemoveTexture(false, configurationName);
            }
        }

        /// <summary>
        /// Update the display of Feature Manager items.
        /// </summary>
        /// <param name="modelDoc">Model to update.</param>
        private void UpdateFeatureManager(ModelDoc2 modelDoc)
        {
            if (Settings.FeatureManagerWidth > 0)
            {
                modelDoc.SetFeatureManagerWidth(Settings.FeatureManagerWidth);
            }

            FeatureManager swFeatureManager = modelDoc.FeatureManager;

            if (Settings.CollapseFlyoutFeatureManager)
            {
                // TODO: Need to implement collapsing the expanded feature manager tree.
            }

            switch (Settings.FeatureFreezeBar)
            {
                case MultipleChoiceOptionEnum.Yes:
                    // TODO: Determine if this works without enabling the feature freeze system option.
                    swFeatureManager.EditFreeze2((int)swMoveFreezeBarTo_e.swMoveFreezeBarToEnd, string.Empty, true, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.EditFreeze2((int)swMoveFreezeBarTo_e.swMoveFreezeBarToTop, string.Empty, true, true);
                    break;
            }

            switch (Settings.ShowFlatTreeView)
            {
                // TODO: Implement showing the TreeView as Flat or Expanded.
                // swfeaturemanager. viewdependancies, show feature details, showhiearchyonly
                case MultipleChoiceOptionEnum.Yes:
                    break;
                case MultipleChoiceOptionEnum.No:
                    break;
            }

            switch (Settings.DoNotShowConfigurationOrDisplayStateNamesIfOnlyOneExist)
            {
                // TODO: determine if there's a way to toggle this setting on and off.
                case MultipleChoiceOptionEnum.Yes:
                    break;
                case MultipleChoiceOptionEnum.No:
                    break;
            }

            switch (Settings.ShowDisplayStateNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowDisplayStateNames = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowDisplayStateNames = false;
                    break;
            }

            switch (Settings.ShowFeatureNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowFeatureName = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowFeatureName = false;
                    break;
            }

            switch (Settings.ShowFeatureDescriptions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowFeatureDescription = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowFeatureDescription = false;
                    break;
            }

            switch (Settings.ShowComponentNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowComponentNames = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowComponentNames = false;
                    break;
            }

            switch (Settings.ShowComponentDescriptions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowComponentDescriptions = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowComponentDescriptions = false;
                    break;
            }

            switch (Settings.ShowComponentConfigurationNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowComponentConfigurationNames = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowComponentConfigurationNames = false;
                    break;
            }

            switch (Settings.ShowComponentConfigurationDescriptions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowComponentConfigurationDescriptions = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowComponentConfigurationDescriptions = false;
                    break;
            }

            switch (Settings.GroupComponentsInAssemblyTree)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.GroupComponentInstances = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.GroupComponentInstances = false;
                    break;
            }
        }

        /// <summary>
        /// Configures the display of each feature in the document.
        /// </summary>
        /// <param name="modelDoc">Model to update features.</param>
        private void UpdateFeatures(ModelDoc2 modelDoc)
        {
            FeatureManager swFeatureManager = modelDoc.FeatureManager;
            UpdateTreeItem(swFeatureManager.GetFeatureTreeRootItem(), modelDoc);
        }

        /// <summary>
        /// Configures the display of graphical control items like lights and the view.
        /// </summary>
        /// <param name="modelDoc">SolidWorks document to configure.</param>
        private void UpdateGraphics(ModelDoc2 modelDoc)
        {
            ModelView swModelView = modelDoc.ActiveView;

            if (Settings.DisplayStyle <= 0)
            {
                swModelView.DisplayMode = Settings.DisplayStyle;
            }

            switch (Settings.EnablePerspectiveView)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swModelView.DisplayMode = 10;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swModelView.DisplayMode = 11;
                    break;
            }

            switch (Settings.DisplayLights)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLights, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLights, 0, false);
                    break;
            }

            switch (Settings.DisplayCameras)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCameras, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCameras, 0, false);
                    break;
            }

            if (Settings.ImageQuality > 0)
            {
                modelDoc.SetTessellationQuality(Convert.ToInt32(Settings.ImageQuality));
            }
        }

        /// <summary>
        /// Updates a model using a given filename using the application settings.
        /// </summary>
        /// <param name="fileName">Full path of the file to update.</param>
        private void UpdateModel(string fileName)
        {
            if (!File.Exists(fileName) || processedDocuments.Contains(fileName) || new FileInfo(fileName).IsReadOnly)
            {
                return;
            }

            UpdateModel(OpenDocument(fileName));
        }

        /// <summary>
        /// This Method does the bulk of the work updating a ModelDoc2 Object based on application settings.
        /// </summary>
        /// <param name="modelDoc">ModelDoc2 document to update.</param>
        private void UpdateModel(ModelDoc2 modelDoc)
        {
            if (modelDoc is null)
            {
                return;
            }

            string fileName = modelDoc.GetPathName();

            if (processedDocuments.Contains(fileName))
            {
                return;
            }

            if (modelDoc.IsOpenedReadOnly())
            {
                processedDocuments.Add(fileName);
                return;
            }

            swDocumentTypes_e documentType = (swDocumentTypes_e)modelDoc.GetType();

            if (documentType != swDocumentTypes_e.swDocPART && documentType != swDocumentTypes_e.swDocASSEMBLY)
            {
                processedDocuments.Add(fileName);
                return;
            }

            if (CheckVersionIsCurrent(modelDoc) && !openDocuments.Contains(fileName) && !Settings.ForceUpdateAssemblyComponents)
            {
                return;
            }

            ActivateDocument(fileName);

            CheckForNumberProperty(modelDoc, string.Empty);

            UpdateFeatureManager(modelDoc);

            UpdateAnnotations(modelDoc);

            UpdateDocumentModelDisplay(modelDoc);

            UpdateGraphics(modelDoc);

            UpdateConfigurations(modelDoc);

            modelDoc.ShowNamedView2("*Isometric", 7);
            modelDoc.ViewZoomtofit2();

            AddVersionkey(modelDoc);

            if (modelDoc.Extension.GetWhatsWrongCount() > 0 && !errorDocuments.Contains(modelDoc.GetPathName()))
            {
                errorDocuments.Add(modelDoc.GetPathName());
            }

            if (!processedDocuments.Contains(fileName))
            {
                processedDocuments.Add(fileName);
            }

            SaveDocument(modelDoc, true, !openDocuments.Contains(fileName));
        }

        /// <summary>
        /// Updates the scene information in a SolidWorks document.
        /// This is unique per Display State, which means unique per Configuration.
        /// </summary>
        /// <param name="modelDoc">SolidWorks Document to update.</param>
        private void UpdateScene(ModelDoc2 modelDoc)
        {
            // Scenes are display state dependant.

            // turn the option off to keep lights when scene changes for all lights in this model
            for (int i = 0; i < modelDoc.GetLightSourceCount(); i++)
            {
                modelDoc.Extension.SetKeepLightInRenderScene(i, false);
            }

            // if a new scene has been specified, replace it with the specified scene
            if (File.Exists(Settings.SceneFileLocation))
            {
                modelDoc.Extension.InsertScene(Settings.SceneFileLocation);
            }
        }

        /// <summary>
        /// Update a SpeedPak Configuration.
        /// </summary>
        /// <param name="modelDoc">Model containing the SpeedPak configuration.</param>
        /// <param name="configurationName">Name of the SpeedPak configuration.</param>
        private void UpdateSpeedPakConfiguration(ModelDoc2 modelDoc, string configurationName)
        {
            Configuration configuration = modelDoc.GetConfigurationByName(configurationName);

            if (configuration is null || !configuration.IsSpeedPak())
            {
                return;
            }

            modelDoc.ShowConfiguration2(configurationName);

            CheckForNumberProperty(modelDoc, configurationName);
            modelDoc.EditRebuild3();
            configuration.UpdateSpeedPak();
        }

        /// <summary>
        /// Configures the display of each feature in the document.
        /// </summary>
        /// <param name="treeControlItem">Tree Item.</param>
        /// <param name="modelDoc">SolidWorks document to configure.</param>
        private void UpdateTreeItem(TreeControlItem treeControlItem, ModelDoc2 modelDoc)
        {
            if (treeControlItem is null)
            {
                return;
            }

            switch ((swTreeControlItemType_e)treeControlItem.ObjectType)
            {
                case swTreeControlItemType_e.swFeatureManagerItem_Unsupported:
                    UpdateTreeItem(treeControlItem.GetFirstChild(), modelDoc);
                    break;
                case swTreeControlItemType_e.swFeatureManagerItem_Feature:
                    Feature swFeature = (Feature)treeControlItem.Object;

                    if (ExcludedFeatureTypes.Contains(swFeature.GetTypeName2()))
                    {
                        UpdateTreeItem(treeControlItem.GetFirstChild(), modelDoc);
                    }

                    UpdateFeature(swFeature, modelDoc);
                    break;
                default:
                    return;
            }

            treeControlItem.Expanded = false;
            UpdateTreeItem(treeControlItem.GetNext(), modelDoc);
        }
    }
}
