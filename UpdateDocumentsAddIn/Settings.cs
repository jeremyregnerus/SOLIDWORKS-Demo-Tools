// <copyright file="Settings.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Documents;
using JSR.BaseClassLibrary;
using JSR.Serialization;
using SolidWorks.Interop.sldworks;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Defines the settings for the addin.
    /// </summary>
    [DataContract]
    public class Settings : BaseClass
    {
        private static readonly string SettingsFilePath = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData), "SOLIDWORKS Demo Tools", "update documents settings.xml");

        [DataMember]
        private bool updateAssemblyComponents = true;

        [DataMember]
        private bool forceUpdateAssemblyComponents = false;

        [DataMember]
        private bool updateSuppressedAndUnloadedComponents = false;

        [DataMember]
        private MultipleChoiceOptionEnum displayOrigins = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showOrigins = MultipleChoiceOptionEnum.NoChange;

        [DataMember]
        private MultipleChoiceOptionEnum displayPlanes = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showPlanes = MultipleChoiceOptionEnum.NoChange;

        [DataMember]
        private MultipleChoiceOptionEnum displayLiveSectionPlanes = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum displayAxis = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showAxis = MultipleChoiceOptionEnum.NoChange;

        [DataMember]
        private MultipleChoiceOptionEnum displayTemporaryAxis = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum displayCoordinateSystem = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showCoordinateSystem = MultipleChoiceOptionEnum.NoChange;

        [DataMember]
        private MultipleChoiceOptionEnum displayReferencePoints = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showReferencePoints = MultipleChoiceOptionEnum.NoChange;

        [DataMember]
        private MultipleChoiceOptionEnum displayRoutingPoints = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showRoutingPoints = MultipleChoiceOptionEnum.NoChange;

        [DataMember]
        private MultipleChoiceOptionEnum displayCenterofGravity = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showCenterofGravity = MultipleChoiceOptionEnum.NoChange;

        [DataMember]
        private MultipleChoiceOptionEnum displaySketches = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showSketches = MultipleChoiceOptionEnum.NoChange;

        [DataMember]
        private MultipleChoiceOptionEnum displaySketchRelationships = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum displayCurves = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showCurves = MultipleChoiceOptionEnum.NoChange;

        [DataMember]
        private bool changeFeatureManagerWidth = true;

        [DataMember]
        private int featureManagerWidth = 227;

        [DataMember]
        private bool collapseFlyoutFeatureManager = true;

        [DataMember]
        private MultipleChoiceOptionEnum doNotShowConfigurationOrDisplayStateNamesIfOnlyOneExist = MultipleChoiceOptionEnum.NoChange;

        [DataMember]
        private MultipleChoiceOptionEnum showDisplayStateNames = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showFeatureNames = MultipleChoiceOptionEnum.Yes;

        [DataMember]
        private MultipleChoiceOptionEnum showFeatureDescriptions = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showComponentNames = MultipleChoiceOptionEnum.Yes;

        [DataMember]
        private MultipleChoiceOptionEnum showComponentDescriptions = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showComponentConfigurationNames = MultipleChoiceOptionEnum.Yes;

        [DataMember]
        private MultipleChoiceOptionEnum showComponentConfigurationDescriptions = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum groupComponentsInAssemblyTree = MultipleChoiceOptionEnum.NoChange;

        [DataMember]
        private MultipleChoiceOptionEnum alwaysDisplayTextSameSize = MultipleChoiceOptionEnum.Yes;

        [DataMember]
        private MultipleChoiceOptionEnum displayAnnotations = MultipleChoiceOptionEnum.Yes;

        [DataMember]
        private MultipleChoiceOptionEnum annotationsUseAssemblySettings = MultipleChoiceOptionEnum.Yes;

        [DataMember]
        private MultipleChoiceOptionEnum showDimensionNames = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showFeatureDimensions = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showDimXpertDimensions = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum displayCosmeticThreads = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showCosmeticThreads = MultipleChoiceOptionEnum.Yes;

        [DataMember]
        private MultipleChoiceOptionEnum displayShadedCosmeticThreads = MultipleChoiceOptionEnum.Yes;

        [DataMember]
        private bool changeDraftingStandard = false;

        [DataMember]
        private string draftingStandardLocation = string.Empty;

        [DataMember]
        private bool removeAppearancesFromDocument = false;

        [DataMember]
        private bool removeAppearancesFromAssemblyComponents = false;

        [DataMember]
        private bool removeAppearancesFromFeatures = false;

        [DataMember]
        private bool removeAppearancesFromBodies = false;

        [DataMember]
        private bool removeAppearancesFromFaces = false;

        [DataMember]
        private MultipleChoiceOptionEnum displayLights = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum displayCameras = MultipleChoiceOptionEnum.No;

        [DataMember]
        private bool changeDisplayStyle = false;

        [DataMember]
        private int displayStyle = 1;

        [DataMember]
        private MultipleChoiceOptionEnum enablePerspectiveView = MultipleChoiceOptionEnum.NoChange;

        [DataMember]
        private bool changeScene = false;

        [DataMember]
        private string scenefileLocation = string.Empty;

        [DataMember]
        private bool changeConfigurationSorting = false;

        [DataMember]
        private int configurationSorting = 1;

        [DataMember]
        private bool addFicticiouPartNumber = false;

        [DataMember]
        private string partNumberProperty = string.Empty;

        [DataMember]
        private MultipleChoiceOptionEnum hideAllTypes = MultipleChoiceOptionEnum.No;

        // Assembly Settings

        /// <summary>
        /// Gets or sets a value indicating whether or not to update the components within an assembly.
        /// </summary>
        public bool UdateAssemblyComponents { get => updateAssemblyComponents; set => SetValue(value, ref updateAssemblyComponents); }

        /// <summary>
        /// Gets or sets a value indicating whether or not to force all components to udpate regardless if they've already been updated.
        /// </summary>
        public bool ForceUpdateAssemblyComponents { get => forceUpdateAssemblyComponents; set => SetValue(value, ref forceUpdateAssemblyComponents); }

        /// <summary>
        /// Gets or sets a value indicating whether or not to update components that are suppressed, lightweight, or otherwise not loaded within an assembly.
        /// </summary>
        public bool UpodateSuppressedAndUloadedComponents { get => updateSuppressedAndUnloadedComponents; set => SetValue(value, ref updateSuppressedAndUnloadedComponents); }

        /// <summary>
        /// Gets or sets an option indicating whether Origins should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum DisplayOrigins { get => displayOrigins; set => SetValue(value, ref displayOrigins); }

        /// <summary>
        /// Gets or sets an option indicating whether Origins should be individually hidden or shown.
        /// </summary>
        public MultipleChoiceOptionEnum ShowOrigins { get => showOrigins; set => SetValue(value, ref showOrigins); }

        /// <summary>
        /// Gets or sets an option indicating whether Planes should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum DisplayPlanes { get => DisplayPlanes; set => SetValue(value, ref displayPlanes); }

        /// <summary>
        /// Gets or sets an option indicating whether Planes should be individually hidden or shown.
        /// </summary>
        public MultipleChoiceOptionEnum ShowPlanes { get => showPlanes; set => SetValue(value, ref showPlanes); }

        // TODO: This option has been moved to the reference geometry settings.

        /// <summary>
        /// Gets or sets an option indicating whether Live Section Planes should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum DisplayLiveSectionPlanes { get => displayLiveSectionPlanes; set => SetValue(value, ref displayLiveSectionPlanes); }

        /// <summary>
        /// Gets or sets an option indicating whether Axis should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum DisplayAxis { get => displayAxis; set => SetValue(value, ref displayAxis); }

        /// <summary>
        /// Gets or sets an option indicating whether Axis should be individually hidden or shown.
        /// </summary>
        public MultipleChoiceOptionEnum ShowAxis { get => showAxis; set => SetValue(value, ref showAxis); }

        /// <summary>
        /// Gets or sets an option indicating whether Temporary Axis should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum DisplayTemporaryAxis { get => displayTemporaryAxis; set => SetValue(value, ref displayTemporaryAxis); }

        /// <summary>
        /// Gets or sets an option indicating whether Coordinate Systems should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum DisplayCoordinateSystems { get => displayCoordinateSystem; set => SetValue(value, ref displayCoordinateSystem); }

        /// <summary>
        /// Gets or sets an option indicating whether Coordinate Systems should be individually hidden or shown.
        /// </summary>
        public MultipleChoiceOptionEnum ShowCoordinateSystems { get => showCoordinateSystem; set => SetValue(value, ref showCoordinateSystem); }

        /// <summary>
        /// Gets or sets an option indicating whether Reference Points should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum DisplayReferencePoints { get => displayReferencePoints; set => SetValue(value, ref displayReferencePoints); }

        /// <summary>
        /// Gets or sets an option indicating whether Reference Points should be individually hidden or shown.
        /// </summary>
        public MultipleChoiceOptionEnum ShowReferencePoints { get => showReferencePoints; set => SetValue(value, ref showReferencePoints); }

        /// <summary>
        /// Gets or sets an option indicating whether Routing Points should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum DisplayRoutingPoints { get => displayRoutingPoints; set => SetValue(value, ref displayRoutingPoints); }

        /// <summary>
        /// Gets or sets an option indicating whether Routing Points should be individually hidden or shown.
        /// </summary>
        public MultipleChoiceOptionEnum ShowRoutingPoints { get => showRoutingPoints; set => SetValue(value, ref showRoutingPoints); }

        // TODO: These center of gravity options are new and not yet incorporated.

        /// <summary>
        /// Gets or sets an option indicating whether Center of Gravity symbols should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum DisplayCenterofGravity { get => displayCenterofGravity; set => SetValue(value, ref displayCenterofGravity); }

        /// <summary>
        /// Gets or sets an option indicating whether Center of Gravity symbols should be individually hidden or shown.
        /// </summary>
        public MultipleChoiceOptionEnum ShowCenterofGravity { get => showCenterofGravity; set => SetValue(value, ref showCenterofGravity); }

        // Model Geometry Settings

        /// <summary>
        /// Gets or sets an option indicating whether Sketches should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum DisplaySketches { get => displaySketches; set => SetValue(value, ref displaySketches); }

        /// <summary>
        /// Gets or sets an option indicating whether Sketches should be individually hidden or shown.
        /// </summary>
        public MultipleChoiceOptionEnum ShowSketches { get => showSketches; set => SetValue(value, ref showSketches); }

        /// <summary>
        /// Gets or sets an option indicating whether Sketch Relationships should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum DisplaySketchRelationships { get => displaySketchRelationships; set => SetValue(value, ref displaySketchRelationships); }

        /// <summary>
        /// Gets or sets an option indicating whether Curves should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum DisplayCurves { get => displayCurves; set => SetValue(value, ref displayCurves); }

        /// <summary>
        /// Gets or sets an option indicating whether Curves should be individually hidden or shown.
        /// </summary>
        public MultipleChoiceOptionEnum ShowCurves { get => showCurves; set => SetValue(value, ref showCurves); }

        /// <summary>
        /// Gets or sets a value indicating whether the width of the Feature Manager should be changed.
        /// </summary>
        public bool ChangeFeatureManagerWidth { get => changeFeatureManagerWidth; set => SetValue(value, ref changeFeatureManagerWidth); }

        /// <summary>
        /// Gets or sets the desired width of the Feature Manager in pixels.
        /// </summary>
        public int FeatureManagerWidth { get => featureManagerWidth; set => SetValue(value, ref featureManagerWidth); }

        /// <summary>
        /// Gets or sets a value indicating whether the Flyout Feature Manager should be collapsed.
        /// </summary>
        public bool CollapseFlyoutFeatureManager { get => collapseFlyoutFeatureManager; set => SetValue(value, ref collapseFlyoutFeatureManager); }

        // TODO: This is a new option that needs to be added.

        /// <summary>
        /// Gets or sets an option indicating whether the option to not show display or configuration names if only one exists is enabled.
        /// </summary>
        public MultipleChoiceOptionEnum DoNotShowConfigurationOrDisplayStateNamesIfOnlyOneExist { get => doNotShowConfigurationOrDisplayStateNamesIfOnlyOneExist; set => SetValue(value, ref doNotShowConfigurationOrDisplayStateNamesIfOnlyOneExist); }

        /// <summary>
        /// Gets or sets an option indicating whether Display State names should be displayed in the Feature Manager.
        /// </summary>
        public MultipleChoiceOptionEnum ShowDisplayStateNames { get => showDisplayStateNames; set => SetValue(value, ref showDisplayStateNames); }

        /// <summary>
        /// Gets or sets an option indicating whether Feature Names should be displayed in the Feature Manager.
        /// </summary>
        public MultipleChoiceOptionEnum ShowFeatureNames { get => showFeatureNames; set => SetValue(value, ref showFeatureNames); }

        /// <summary>
        /// Gets or sets an option indicating whether Feature Descriptions should be displayed in the Feature Manager.
        /// </summary>
        public MultipleChoiceOptionEnum ShowFeatureDescriptions { get => showFeatureDescriptions; set => SetValue(value, ref showFeatureDescriptions); }

        /// <summary>
        /// Gets or sets an option indicating whether Component Names should be displayed in the Feature Manager.
        /// </summary>
        public MultipleChoiceOptionEnum ShowComponentsNames { get => showComponentNames; set => SetValue(value, ref showComponentNames); }

        /// <summary>
        /// Gets or sets an option indicating whether Component Descriptions should be displayed in the Feature Manager.
        /// </summary>
        public MultipleChoiceOptionEnum ShowComponentDescriptions { get => showComponentDescriptions; set => SetValue(value, ref showComponentDescriptions); }

        /// <summary>
        /// Gets or sets an option indicating whether Component Configuration Names should be displayed in the Feature Manager.
        /// </summary>
        public MultipleChoiceOptionEnum ShowComponentConfigurationNames { get => showComponentConfigurationNames; set => SetValue(value, ref showComponentConfigurationNames); }

        /// <summary>
        /// Gets or sets an option indicating whether Component Configuration Descriptions should be displayed in the Feature Manager.
        /// </summary>
        public MultipleChoiceOptionEnum ShowComponentConfigurationDescriptions { get => showComponentConfigurationDescriptions; set => SetValue(value, ref showComponentConfigurationDescriptions); }

        /// <summary>
        /// Gets or sets an option indicating whether to group the same Components in the Feature Manager.
        /// </summary>
        public MultipleChoiceOptionEnum GroupComponentsInAssemblyTree { get => groupComponentsInAssemblyTree; set => SetValue(value, ref groupComponentsInAssemblyTree); }

        // Annotation Settings

        /// <summary>
        /// Gets or sets an option indicating whether to always display annotation text at the same size regardless of zoom level.
        /// </summary>
        public MultipleChoiceOptionEnum AlwaysDisplayTextSameSize { get => alwaysDisplayTextSameSize; set => SetValue(value, ref alwaysDisplayTextSameSize); }

        /// <summary>
        /// Gets or sets an option indicating whether to display any annotations within the model.
        /// </summary>
        public MultipleChoiceOptionEnum DisplayAnnotations { get => displayAnnotations; set => SetValue(value, ref displayAnnotations); }

        /// <summary>
        /// Gets or sets an option indicating whether components should honor the assembly annotation settings.
        /// </summary>
        public MultipleChoiceOptionEnum AnnotationsUseAssemblySettings { get => annotationsUseAssemblySettings; set => SetValue(value, ref annotationsUseAssemblySettings); }

        /// <summary>
        /// Gets or sets an option indicating whether dimensions should display their names.
        /// </summary>
        public MultipleChoiceOptionEnum ShowDimensionNames { get => showDimensionNames; set => SetValue(value, ref showDimensionNames); }

        /// <summary>
        /// Gets or sets an option indicating whether features should display their dimensions.
        /// </summary>
        public MultipleChoiceOptionEnum ShowFeatureDimensions { get => showFeatureDimensions; set => SetValue(value, ref showFeatureDimensions); }

        /// <summary>
        /// Gets or sets an option indicating whether DimXpert dimensions are displayed.
        /// </summary>
        public MultipleChoiceOptionEnum ShowDimXpertDimensions { get => showDimXpertDimensions; set => SetValue(value, ref showDimXpertDimensions); }

        /// <summary>
        /// Gets or sets an option indicating whether Cosmetic Threads should be visible.
        /// </summary>
        public MultipleChoiceOptionEnum DisplayCosmeticThreads { get => displayCosmeticThreads; set => SetValue(value, ref displayCosmeticThreads); }

        /// <summary>
        /// Gets or sets an option indicating whether to hide or show each Cosmetic Thread in the model.
        /// </summary>
        public MultipleChoiceOptionEnum ShowCosmeticThreads { get => showCosmeticThreads; set => SetValue(value, ref showCosmeticThreads); }

        /// <summary>
        /// Gets or sets an option indicating whether Shaded Cosmetic Threads should be visible.
        /// </summary>
        public MultipleChoiceOptionEnum DisplayShadedCosmeticThreads { get => displayShadedCosmeticThreads; set => SetValue(value, ref displayShadedCosmeticThreads); }

        /// <summary>
        /// Gets or sets a value indicating whether the Drafting Standard should be changed.
        /// </summary>
        public bool ChangeDraftingStandard { get => changeDraftingStandard; set => SetValue(value, ref changeDraftingStandard); }

        /// <summary>
        /// Gets or sets the location of the Drafting Standard file to use when changing the standard.
        /// </summary>
        public string DraftingStandardLocation { get => draftingStandardLocation; set => SetValue(value, ref draftingStandardLocation); }

        // Appearance settings

        /// <summary>
        /// Gets or sets a value indicating whether appearances should be removed from the Document level.
        /// </summary>
        public bool RemoveAppearancesFromDocument { get => removeAppearancesFromDocument; set => SetValue(value, ref removeAppearancesFromDocument); }

        /// <summary>
        /// Gets or sets a value indicating whether appearances should be removed from Components at the Assembly level.
        /// </summary>
        public bool RemoveAppearancesFromAssemblyComponents { get => removeAppearancesFromAssemblyComponents; set => SetValue(value, ref removeAppearancesFromAssemblyComponents); }

        /// <summary>
        /// Gets or sets a value indicating whether appearances should be removed from Features.
        /// </summary>
        public bool RemoveAppearancesFromFeatures { get => removeAppearancesFromFeatures; set => SetValue(value, ref removeAppearancesFromFeatures); }

        /// <summary>
        /// Gets or sets a value indicating whether appearances should be removed from Bodies.
        /// </summary>
        public bool RemoveAppearancesFromBodies { get => removeAppearancesFromBodies; set => SetValue(value, ref removeAppearancesFromBodies); }

        /// <summary>
        /// Gets or sets a value indicating whether appearances should be removed from Faces.
        /// </summary>
        public bool RemoveAppearancesFromFaces { get => removeAppearancesFromFaces; set => SetValue(value, ref removeAppearancesFromFaces); }

        // Scene settings

        /// <summary>
        /// Gets or sets an option indicating whether Lights should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum DisplayLights { get => displayLights; set => SetValue(value, ref displayLights); }

        /// <summary>
        /// Gets or sets an option indicating whether Cameras should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum DisplayCameras { get => displayCameras; set => SetValue(value, ref displayCameras); }

        // TODO: Determine if a single int can include the option for no change.

        /// <summary>
        /// Gets or sets a value indicating whether the display style should be changed.
        /// </summary>
        public bool ChangeDisplayStyle { get => changeDisplayStyle; set => SetValue(value, ref changeDisplayStyle); }

        /// <summary>
        /// Gets or sets a value indicating which display style to use.
        /// </summary>
        public int DisplayStyle { get => displayStyle; set => SetValue(value, ref displayStyle); }

        /// <summary>
        /// Gets or sets an option indicating whether Cameras should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum EnablePerspectiveView { get => enablePerspectiveView; set => SetValue(value, ref enablePerspectiveView); }

        /// <summary>
        /// Gets or sets a value indicating whether or not to change the scene.
        /// </summary>
        public bool ChangeScene { get => changeScene; set => SetValue(value, ref changeScene); }

        /// <summary>
        /// Gets or sets the scene file to use when changing the scene.
        /// </summary>
        public string SceneFileLocation { get => scenefileLocation; set => SetValue(value, ref scenefileLocation); }

        // Configuration settings
        // TODO: Determine if a single int can be used and include not sorting.

        /// <summary>
        /// Gets or sets a value indicating whether the configurations should be sorted.
        /// </summary>
        public bool ChangeConfigurationSorting { get => changeConfigurationSorting; set => SetValue(value, ref changeConfigurationSorting); }

        /// <summary>
        /// Gets or sets a value indicating the order in which configurations should be sorted.
        /// </summary>
        public int ConfigurationSorting { get => configurationSorting; set => SetValue(value, ref configurationSorting); }

        // Other settings

        // TODO: Change this to when the part number property name is empty to not add a part number, when one is present add a number.

        /// <summary>
        /// Gets or sets a value indicating whether or not to add a ficticious part number.
        /// </summary>
        public bool AddFicticiousPartNumber { get => addFicticiouPartNumber; set => SetValue(value, ref addFicticiouPartNumber); }

        /// <summary>
        /// Gets or sets the name of the custom property to add the ficticious part number to.
        /// </summary>
        public string PartNumberProperty { get => partNumberProperty; set => SetValue(value, ref partNumberProperty); }

        /// <summary>
        /// Gets or sets an option indicating whether or not to hide all types from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum HideAllTypes { get => hideAllTypes; set => SetValue(value, ref hideAllTypes); }

        /// <summary>
        /// Gets a key specifiying the unique settings that have been applied to the file.
        /// </summary>
        /// <param name="solidWorksVersion">The version of SolidWorks that is running the addin.</param>
        /// <returns>An MD5 hash string created from the settings used.</returns>
        public string GetUpdateKey(int solidWorksVersion)
        {
            List<string> list = new List<string>() { solidWorksVersion.ToString(), Assembly.GetExecutingAssembly().GetName().Version.ToString() };

            foreach (PropertyInfo prop in GetType().GetRuntimeProperties().Where(p => p.CanRead))
            {
                list.Add(prop.GetValue(this).ToString());
            }

            return GetMd5(string.Join(", ", list));
        }

        /// <summary>
        /// Loads the settings from the roaming appdata folder.
        /// </summary>
        /// <returns>The saved settings.</returns>
        public static Settings Load()
        {
            try
            {
                if (File.Exists(SettingsFilePath))
                {
                    DataContractFileSerializer<Settings> serializer = new DataContractFileSerializer<Settings>();
                    return serializer.LoadFile(SettingsFilePath);
                }
                else
                {
                    return new Settings();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return new Settings();
            }
        }

        /// <summary>
        /// Saves a <see cref="Settings"/> file to the roaming appdata folder.
        /// </summary>
        /// <param name="settings">Settings to save.</param>
        public static void Save(Settings settings)
        {
            try
            {
                if (settings != null)
                {
                    if (!Directory.Exists(Path.GetDirectoryName(SettingsFilePath)))
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(SettingsFilePath));
                    }

                    DataContractFileSerializer<Settings> serializer = new DataContractFileSerializer<Settings>();
                    serializer.SaveFile(settings, SettingsFilePath);
                    settings.AcceptChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Security", "CA5351:Do Not Use Broken Cryptographic Algorithms", Justification = "Not used for encryption purposes.")]
        private static string GetMd5(string value)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputbytes = Encoding.ASCII.GetBytes(value);
                byte[] hash = md5.ComputeHash(inputbytes);

                StringBuilder sb = new StringBuilder();

                for (int i = 0; i < hash.Length; i++)
                {
                    sb.Append(hash[i].ToString("x2"));
                }

                return sb.ToString();
            }
        }
    }
}
