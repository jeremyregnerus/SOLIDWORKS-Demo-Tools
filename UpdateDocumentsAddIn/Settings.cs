// <copyright file="Settings.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.Text;
using JSR.BaseClassLibrary;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Defines the settings for the addin.
    /// </summary>
    [DataContract]
    public class Settings : BaseClass
    {
        private string settingsKey;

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
        private MultipleChoiceOptionEnum displayCenterofMass = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showCenterofMass = MultipleChoiceOptionEnum.NoChange;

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
        private int featureManagerWidth = 227;

        [DataMember]
        private bool collapseFlyoutFeatureManager = true;

        [DataMember]
        private MultipleChoiceOptionEnum featureFreezeBar = MultipleChoiceOptionEnum.No;

        [DataMember]
        private MultipleChoiceOptionEnum showFlatTreeView = MultipleChoiceOptionEnum.NoChange;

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
        private int displayStyle = 5;

        [DataMember]
        private MultipleChoiceOptionEnum enablePerspectiveView = MultipleChoiceOptionEnum.NoChange;

        [DataMember]
        private double imageQuality = 49;

        [DataMember]
        private string scenefileLocation = string.Empty;

        [DataMember]
        private int configurationSorting = 1;

        [DataMember]
        private string partNumberProperty = "Number";

        [DataMember]
        private MultipleChoiceOptionEnum hideAllTypes = MultipleChoiceOptionEnum.No;

        /// <summary>
        /// Initializes a new instance of the <see cref="Settings"/> class.
        /// </summary>
        public Settings()
        {
            UpdateSettingsKey();
        }

        /// <summary>
        /// Gets the key string for the current settings.
        /// </summary>
        public string SettingsKey
        {
            get => settingsKey;

            private set
            {
                settingsKey = value;
                NotifyPropertyChanged(nameof(SettingsKey));
            }
        }

        // Assembly Settings

        /// <summary>
        /// Gets or sets a value indicating whether or not to update the components within an assembly.
        /// </summary>
        public bool UpdateAssemblyComponents { get => updateAssemblyComponents; set => SetValue(value, ref updateAssemblyComponents); }

        /// <summary>
        /// Gets or sets a value indicating whether or not to force all components to udpate regardless if they've already been updated.
        /// </summary>
        public bool ForceUpdateAssemblyComponents { get => forceUpdateAssemblyComponents; set => SetValue(value, ref forceUpdateAssemblyComponents); }

        /// <summary>
        /// Gets or sets a value indicating whether or not to update components that are suppressed, lightweight, or otherwise not loaded within an assembly.
        /// </summary>
        public bool UpdateSuppressedAndUloadedComponents { get => updateSuppressedAndUnloadedComponents; set => SetValue(value, ref updateSuppressedAndUnloadedComponents); }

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
        public MultipleChoiceOptionEnum DisplayPlanes { get => displayPlanes; set => SetValue(value, ref displayPlanes); }

        /// <summary>
        /// Gets or sets an option indicating whether Planes should be individually hidden or shown.
        /// </summary>
        public MultipleChoiceOptionEnum ShowPlanes { get => showPlanes; set => SetValue(value, ref showPlanes); }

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

        /// <summary>
        /// Gets or sets an option indicating whether Center of Gravity symbols should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum DisplayCenterofMass { get => displayCenterofMass; set => SetValue(value, ref displayCenterofMass); }

        /// <summary>
        /// Gets or sets an option indicating whether Center of Gravity symbols should be individually hidden or shown.
        /// </summary>
        public MultipleChoiceOptionEnum ShowCenterOfMass { get => showCenterofMass; set => SetValue(value, ref showCenterofMass); }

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
        /// Gets or sets the desired width of the Feature Manager in pixels.
        /// </summary>
        public int FeatureManagerWidth { get => featureManagerWidth; set => SetValue(value, ref featureManagerWidth); }

        /// <summary>
        /// Gets or sets a value indicating whether the Flyout Feature Manager should be collapsed.
        /// </summary>
        public bool CollapseFlyoutFeatureManager { get => collapseFlyoutFeatureManager; set => SetValue(value, ref collapseFlyoutFeatureManager); }

        /// <summary>
        /// Gets or sets an option indicating whether the Feature Freeze bar should be rolled back or forward.
        /// </summary>
        public MultipleChoiceOptionEnum FeatureFreezeBar { get => featureFreezeBar; set => SetValue(value, ref featureFreezeBar); }

        /// <summary>
        /// Gets or sets an option indicating whether the Tree should be flattened.
        /// </summary>
        public MultipleChoiceOptionEnum ShowFlatTreeView { get => showFlatTreeView; set => SetValue(value, ref showFlatTreeView); }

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
        public MultipleChoiceOptionEnum ShowComponentNames { get => showComponentNames; set => SetValue(value, ref showComponentNames); }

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

        /// <summary>
        /// Gets or sets a value indicating which display style to use.
        /// </summary>
        public int DisplayStyle { get => displayStyle; set => SetValue(value, ref displayStyle); }

        /// <summary>
        /// Gets or sets an option indicating whether Cameras should be displayed from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum EnablePerspectiveView { get => enablePerspectiveView; set => SetValue(value, ref enablePerspectiveView); }

        /// <summary>
        /// Gets or sets the scene file to use when changing the scene.
        /// </summary>
        public string SceneFileLocation { get => scenefileLocation; set => SetValue(value, ref scenefileLocation); }

        /// <summary>
        /// Gets or sets the percentage of image quality.
        /// </summary>
        public double ImageQuality
        {
            get => imageQuality;
            set
            {
                if (SetValue(value, ref imageQuality))
                {
                    NotifyPropertyChanged(nameof(ImageQualityDisplay));
                }
            }
        }

        /// <summary>
        /// Gets the display value for the Image Quality.
        /// </summary>
        public int ImageQualityDisplay { get => Convert.ToInt32(ImageQuality); }

        // Configuration settings

        /// <summary>
        /// Gets or sets a value indicating the order in which configurations should be sorted.
        /// </summary>
        public int ConfigurationSorting { get => configurationSorting; set => SetValue(value, ref configurationSorting); }

        // Other settings

        /// <summary>
        /// Gets or sets the name of the custom property to add the ficticious part number to.
        /// </summary>
        public string PartNumberProperty { get => partNumberProperty; set => SetValue(value, ref partNumberProperty); }

        /// <summary>
        /// Gets or sets an option indicating whether or not to hide all types from the View menu.
        /// </summary>
        public MultipleChoiceOptionEnum HideAllTypes { get => hideAllTypes; set => SetValue(value, ref hideAllTypes); }

        /// <inheritdoc/>
        protected override bool SetValue<T>(T value, ref T backingField, [CallerMemberName] string propertyName = null)
        {
            if (base.SetValue(value, ref backingField, propertyName))
            {
                UpdateSettingsKey();
                return true;
            }

            return false;
        }

        [OnDeserialized]
        private void OnDeserialized(StreamingContext sc)
        {
            UpdateSettingsKey();
        }

        /// <summary>
        /// Sets the <see cref="SettingsKey"/> to the current settings that have been selected.
        /// </summary>
        private void UpdateSettingsKey()
        {
            List<string> list = new List<string>()
            {
                AddIn.SolidWorks.GetLatestSupportedFileVersion().ToString(),
                Assembly.GetExecutingAssembly().GetName().Version.ToString(),
                updateAssemblyComponents.ToString(),
                forceUpdateAssemblyComponents.ToString(),
                updateSuppressedAndUnloadedComponents.ToString(),
                displayOrigins.ToString(),
                showOrigins.ToString(),
                displayPlanes.ToString(),
                showPlanes.ToString(),
                displayLiveSectionPlanes.ToString(),
                displayAxis.ToString(),
                showAxis.ToString(),
                displayTemporaryAxis.ToString(),
                displayCoordinateSystem.ToString(),
                showCoordinateSystem.ToString(),
                displayReferencePoints.ToString(),
                showReferencePoints.ToString(),
                displayRoutingPoints.ToString(),
                showRoutingPoints.ToString(),
                displayCenterofMass.ToString(),
                showCenterofMass.ToString(),
                displaySketches.ToString(),
                showSketches.ToString(),
                displaySketchRelationships.ToString(),
                displayCurves.ToString(),
                showCurves.ToString(),
                featureManagerWidth.ToString(),
                collapseFlyoutFeatureManager.ToString(),
                featureFreezeBar.ToString(),
                showFlatTreeView.ToString(),
                doNotShowConfigurationOrDisplayStateNamesIfOnlyOneExist.ToString(),
                showDisplayStateNames.ToString(),
                showFeatureNames.ToString(),
                showFeatureDescriptions.ToString(),
                showComponentNames.ToString(),
                showComponentDescriptions.ToString(),
                showComponentConfigurationNames.ToString(),
                showComponentConfigurationDescriptions.ToString(),
                groupComponentsInAssemblyTree.ToString(),
                alwaysDisplayTextSameSize.ToString(),
                displayAnnotations.ToString(),
                annotationsUseAssemblySettings.ToString(),
                showDimensionNames.ToString(),
                showFeatureDimensions.ToString(),
                showDimXpertDimensions.ToString(),
                displayCosmeticThreads.ToString(),
                showCosmeticThreads.ToString(),
                displayShadedCosmeticThreads.ToString(),
                changeDraftingStandard.ToString(),
                draftingStandardLocation,
                removeAppearancesFromDocument.ToString(),
                removeAppearancesFromAssemblyComponents.ToString(),
                removeAppearancesFromFeatures.ToString(),
                removeAppearancesFromBodies.ToString(),
                removeAppearancesFromFaces.ToString(),
                displayLights.ToString(),
                displayCameras.ToString(),
                displayStyle.ToString(),
                enablePerspectiveView.ToString(),
                scenefileLocation,
                imageQuality.ToString(),
                configurationSorting.ToString(),
                partNumberProperty,
                hideAllTypes.ToString(),
            };

            SettingsKey = GetMd5(string.Join(", ", list));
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
