// <copyright file="Update.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.IO;
using DocumentTypes;
using JSR.NumberGenerator;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace UpdateDocuments
{
    /// <summary>
    /// Performs the updating of SolidWorks documents.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0010:Add missing cases", Justification = "Multiple Selections that do not require all cases.")]
    public class Update
    {
        private const string VersionPropertyName = "VersionInfo";
        private static readonly List<string> ExcludedFeatureTypes = new List<string>() { "HistoryFolder", "FavoriteFolder", "SensorFolder", "DocsFolder", "DetailCabinet", "CommentsFolder", "EqnFolder", "Reference", "MateGroup", "MateUpdatePoint", "SolidBodyFolder", "SurfaceBodyFolder", "MaterialFolder", "EnvFolder", "InContextFeatHolder" };

        private readonly SldWorks swApp;
        private readonly Settings settings;

        /// <summary>
        /// Initializes a new instance of the <see cref="Update"/> class.
        /// </summary>
        /// <param name="sldWorks">The SolidWorks application to use for this Update.</param>
        /// <param name="settings">The Settings to use for this Update.</param>
        public Update(SldWorks sldWorks, Settings settings)
        {
            swApp = sldWorks;
            this.settings = settings;
        }

        /// <summary>
        /// Gets a list of all the documents that have been processed.
        /// </summary>
        public List<Status> ProcessedDocuments { get; private set; } = new List<Status>();

        /// <summary>
        /// Updates a SolidWorks document.
        /// </summary>
        /// <param name="fileName">Full filepath of the document to update.</param>
        public void UpdateModel(string fileName)
        {
            if (SolidWorksDocumentTypes.GetSolidWorksDocumentType(fileName) != swDocumentTypes_e.swDocASSEMBLY && SolidWorksDocumentTypes.GetSolidWorksDocumentType(fileName) != swDocumentTypes_e.swDocPART)
            {
                return;
            }

            if (ProcessedDocuments.Exists(s => s.FilePath.Equals(fileName, StringComparison.OrdinalIgnoreCase)))
            {
                return;
            }

            if (!File.Exists(fileName))
            {
                ProcessedDocuments.Add(new Status() { FilePath = fileName, Exists = false });
                return;
            }

            if (new FileInfo(fileName).IsReadOnly)
            {
                ProcessedDocuments.Add(new Status() { FilePath = fileName, ReadOnly = true });
                return;
            }

            UpdateModel(OpenDocument(fileName));
        }

        /// <summary>
        /// Updates a SolidWorks document.
        /// </summary>
        /// <param name="model">Model Document to update.</param>
        public void UpdateModel(ModelDoc2 model)
        {
            if (model is null)
            {
                return;
            }

            Status status = new Status() { FilePath = model.GetPathName() };

            if (ProcessedDocuments.Exists(x => x.FilePath.Equals(status.FilePath, StringComparison.OrdinalIgnoreCase)))
            {
                return;
            }

            ProcessedDocuments.Add(status);

            if (model.IsOpenedReadOnly())
            {
                status.ReadOnly = true;
                return;
            }

            swDocumentTypes_e documentType = (swDocumentTypes_e)model.GetType();

            if (documentType != swDocumentTypes_e.swDocPART && documentType != swDocumentTypes_e.swDocASSEMBLY)
            {
                status.Incompatible = true;
                return;
            }

            if (CheckVersionInformation(model))
            {
                status.Updated = true;

                if (!settings.ForceUpdateAssemblyComponents)
                {
                    return;
                }
            }

            ActivateDocument(status.FilePath);

            UpdateCustomProperties(model, string.Empty);

            UpdateUserPreferenceToggles(model);

            if (File.Exists(settings.DraftingStandardLocation))
            {
                model.Extension.SetUserPreferenceString((int)swUserPreferenceStringValue_e.swFileLocationsDraftingStandard, 0, settings.DraftingStandardLocation);
            }

            UpdateFeatureManager(model);

            UpdateGraphics(model);

            UpdateConfigurations(model, status);

            model.ShowNamedView2("*Isometric", 7);
            model.ViewZoomtofit2();

            AddVersionKeyToModel(model);

            if (model.Extension.GetWhatsWrongCount() > 0)
            {
                status.ErrorsOrWarnings = true;
            }

            SaveDocument(model);
        }

        /// <summary>
        /// Updates multiple SolidWorks documents.
        /// </summary>
        /// <param name="fileNames">List of filenames to update.</param>
        public void UpdateModels(List<string> fileNames)
        {
            foreach (string fileName in fileNames)
            {
                UpdateModel(fileName);
            }
        }

        /// <summary>
        /// Updates multiple SolidWorks documents.
        /// </summary>
        /// <param name="models">A list of SolidWorks documents.</param>
        public void UpdateModels(List<ModelDoc2> models)
        {
            foreach (ModelDoc2 model in models)
            {
                UpdateModel(model);
            }
        }

        private static void UpdateFeatureVisibility(Feature feature, ModelDoc2 model, MultipleChoiceOptionEnum choice)
        {
            feature.Select2(false, 0);

            switch (choice)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.UnBlankRefGeom();
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.BlankRefGeom();
                    break;
                default:
                    break;
            }
        }

        private static void UpdateUserPreferenceToggle(ModelDoc2 model, swUserPreferenceToggle_e toggle, MultipleChoiceOptionEnum choice)
        {
            switch (choice)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)toggle, (int)swUserPreferenceOption_e.swDetailingNoOptionSpecified, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)toggle, (int)swUserPreferenceOption_e.swDetailingNoOptionSpecified, false);
                    break;
                default:
                    break;
            }
        }

        private ModelDoc2 ActivateDocument(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }

            int errors = 0;
            ModelDoc2 model = swApp.ActivateDoc3(fileName, true, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc, ref errors);

            return model;
        }

        private bool CheckVersionInformation(ModelDoc2 model)
        {
            model.Extension.CustomPropertyManager[string.Empty].Get5(VersionPropertyName, false, out string value, out _, out _);
            return value == settings.SettingsKey;
        }

        private ModelDoc2 OpenDocument(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }

            foreach (ModelDoc2 model in swApp.GetDocuments())
            {
                if (model.GetPathName().Equals(fileName, StringComparison.OrdinalIgnoreCase))
                {
                    return model;
                }
            }

            swOpenDocOptions_e openOptions = swOpenDocOptions_e.swOpenDocOptions_Silent;
            int errors = 0;
            int warnings = 0;

            return swApp.OpenDoc6(fileName, (int)SolidWorksDocumentTypes.GetSolidWorksDocumentType(Path.GetExtension(fileName)), (int)openOptions, string.Empty, ref errors, ref warnings);
        }

        private void AddVersionKeyToModel(ModelDoc2 model)
        {
            CustomPropertyManager swCustomPropertyManager = model.Extension.CustomPropertyManager[string.Empty];

            swCustomPropertyManager.Add3(VersionPropertyName, (int)swCustomInfoType_e.swCustomInfoText, settings.SettingsKey, (int)swCustomPropertyAddOption_e.swCustomPropertyOnlyIfNew);
            swCustomPropertyManager.Set2(VersionPropertyName, settings.SettingsKey);
        }

        private void RemoveAppearancesFromBodiesAndFaces(PartDoc part, string configurationName)
        {
            if (part is null)
            {
                return;
            }

            List<Body2> bodies = new List<Body2>(part.GetBodies2((int)swBodyType_e.swAllBodies, false));

            foreach (Body2 swBody in bodies)
            {
                if (settings.RemoveAppearancesFromBodies)
                {
                    swBody.RemoveMaterialProperty((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                    swBody.RemoveTexture(configurationName);
                }

                if (settings.RemoveAppearancesFromFaces && swBody.GetFaceCount() > 0)
                {
                    foreach (Face2 swFace in swBody.GetFaces())
                    {
                        swFace.RemoveMaterialProperty2((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                        swFace.RemoveTexture2(configurationName);
                    }
                }
            }
        }

        private void SaveDocument(ModelDoc2 model)
        {
            if (model is null)
            {
                return;
            }

            model.EditRebuild3();

            swSaveAsOptions_e options = swSaveAsOptions_e.swSaveAsOptions_Silent;
            int errors = 0;
            int warnings = 0;

            model.Save3((int)options, ref errors, ref warnings);
            model.Close();

            swApp.CloseDoc(model.GetPathName());
        }

        private void UpdateConfiguration(ModelDoc2 model, string configurationName, Status status)
        {
            model.ShowConfiguration2(configurationName);

            // NOTE: Scenes are display state dependant.
            for (int i = 0; i < model.GetLightSourceCount(); i++)
            {
                model.Extension.SetKeepLightInRenderScene(i, false);
            }

            if (File.Exists(settings.SceneFileLocation))
            {
                model.Extension.InsertScene(settings.SceneFileLocation);
            }

            UpdateCustomProperties(model, configurationName);

            UpdateFeatures(model.FeatureManager.GetFeatureTreeRootItem(), model, status);

            if (settings.RemoveAppearancesFromDocument)
            {
                model.Extension.RemoveMaterialProperty((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                model.Extension.RemoveTexture2(configurationName);
            }

            if (model.GetType() == (int)swDocumentTypes_e.swDocPART && (settings.RemoveAppearancesFromBodies || settings.RemoveAppearancesFromFaces))
            {
                RemoveAppearancesFromBodiesAndFaces((PartDoc)model, configurationName);
            }

            model.EditRebuild3();
        }

        private void UpdateConfigurations(ModelDoc2 model, Status status)
        {
            if (model.GetConfigurationCount() > 1)
            {
                status.MultipleConfigurations = true;
            }

            if (settings.ConfigurationSorting >= 0)
            {
                model.ConfigurationManager.SortConfigurationTree(settings.ConfigurationSorting);
            }

            string activeConfiguration = model.ConfigurationManager.ActiveConfiguration.Name;

            List<string> speedPakConfigurations = new List<string>();

            foreach (string configurationName in model.GetConfigurationNames())
            {
                Configuration swConfiguration = model.GetConfigurationByName(configurationName);

                if (swConfiguration.IsSpeedPak())
                {
                    speedPakConfigurations.Add(configurationName);
                }
                else
                {
                    UpdateConfiguration(model, configurationName, status);
                }
            }

            foreach (string configurationName in speedPakConfigurations)
            {
                UpdateSpeedPakConfiguration(model, configurationName);
            }

            model.ShowConfiguration2(activeConfiguration);
        }

        private void UpdateCustomProperties(ModelDoc2 model, string configurationName)
        {
            CustomPropertyManager customPropertyManager = model.Extension.CustomPropertyManager[configurationName];

            if (!string.IsNullOrEmpty(settings.PartNumberProperty))
            {
                customPropertyManager.Get5(settings.PartNumberProperty, true, out string number, out _, out _);

                if (string.IsNullOrEmpty(number))
                {
                    number = SerialNumber.GetFormattedSerialNumber();

                    customPropertyManager.Add3(settings.PartNumberProperty, (int)swCustomInfoType_e.swCustomInfoText, number, (int)swCustomPropertyAddOption_e.swCustomPropertyOnlyIfNew);
                    customPropertyManager.Set2(settings.PartNumberProperty, number);
                }
            }
        }

        private void UpdateFeature(Feature feature, ModelDoc2 model, Status status)
        {
            if (feature.ListExternalFileReferencesCount() > 0)
            {
                status.ExternalReferences = true;
            }

            switch (feature.GetTypeName2())
            {
                case "OriginProfileFeature":
                    UpdateFeatureVisibility(feature, model, settings.ShowOrigins);
                    break;
                case "RefPlane":
                    UpdateFeatureVisibility(feature, model, settings.ShowPlanes);
                    break;
                case "RefAxis":
                    UpdateFeatureVisibility(feature, model, settings.ShowAxis);
                    break;
                case "CoordSys":
                    UpdateFeatureVisibility(feature, model, settings.ShowCoordinateSystems);
                    break;
                case "RefPoint":
                    UpdateFeatureVisibility(feature, model, settings.ShowReferencePoints);
                    break;
                case "RoutePoint":
                case "ConnectionPoint":
                    UpdateFeatureVisibility(feature, model, settings.ShowRoutingPoints);
                    break;
                case "ProfileFeature":
                    UpdateFeatureVisibility(feature, model, settings.ShowSketches);
                    break;
                case "RefCurve":
                    UpdateFeatureVisibility(feature, model, settings.ShowCurves);
                    break;
                case "CenterOfMass":
                    UpdateFeatureVisibility(feature, model, settings.ShowCenterOfMass);
                    break;
                case "CosmeticThread":
                    UpdateFeatureVisibility(feature, model, settings.ShowCosmeticThreads);
                    break;
                case "Helix":
                    status.Helixes = true;
                    UpdateFeatureVisibility(feature, model, settings.ShowCurves);
                    break;
            }

            if (settings.RemoveAppearancesFromFeatures)
            {
                feature.RemoveMaterialProperty2((int)swInConfigurationOpts_e.swThisConfiguration, model.ConfigurationManager.ActiveConfiguration.Name);
                feature.RemoveTexture(false, model.ConfigurationManager.ActiveConfiguration.Name);
            }
        }

        private void UpdateFeatureManager(ModelDoc2 model)
        {
            if (settings.FeatureManagerWidth > 0)
            {
                model.SetFeatureManagerWidth(settings.FeatureManagerWidth);
            }

            FeatureManager swFeatureManager = model.FeatureManager;

            if (settings.CollapseFlyoutFeatureManager)
            {
                // TODO: Need to implement collapsing the expanded feature manager tree.
            }

            switch (settings.FeatureFreezeBar)
            {
                case MultipleChoiceOptionEnum.Yes:
                    // TODO: Determine if this works without enabling the feature freeze system option.
                    swFeatureManager.EditFreeze2((int)swMoveFreezeBarTo_e.swMoveFreezeBarToEnd, string.Empty, true, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.EditFreeze2((int)swMoveFreezeBarTo_e.swMoveFreezeBarToTop, string.Empty, true, true);
                    break;
            }

            switch (settings.ShowFlatTreeView)
            {
                // TODO: Implement showing the TreeView as Flat or Expanded.
                // swfeaturemanager. viewdependancies, show feature details, showhiearchyonly
                case MultipleChoiceOptionEnum.Yes:
                    break;
                case MultipleChoiceOptionEnum.No:
                    break;
            }

            switch (settings.DoNotShowConfigurationOrDisplayStateNamesIfOnlyOneExist)
            {
                // TODO: determine if there's a way to toggle this setting on and off.
                case MultipleChoiceOptionEnum.Yes:
                    break;
                case MultipleChoiceOptionEnum.No:
                    break;
            }

            switch (settings.ShowDisplayStateNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowDisplayStateNames = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowDisplayStateNames = false;
                    break;
            }

            switch (settings.ShowFeatureNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowFeatureName = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowFeatureName = false;
                    break;
            }

            switch (settings.ShowFeatureDescriptions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowFeatureDescription = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowFeatureDescription = false;
                    break;
            }

            switch (settings.ShowComponentNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowComponentNames = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowComponentNames = false;
                    break;
            }

            switch (settings.ShowComponentDescriptions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowComponentDescriptions = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowComponentDescriptions = false;
                    break;
            }

            switch (settings.ShowComponentConfigurationNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowComponentConfigurationNames = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowComponentConfigurationNames = false;
                    break;
            }

            switch (settings.ShowComponentConfigurationDescriptions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.ShowComponentConfigurationDescriptions = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.ShowComponentConfigurationDescriptions = false;
                    break;
            }

            switch (settings.GroupComponentsInAssemblyTree)
            {
                case MultipleChoiceOptionEnum.Yes:
                    swFeatureManager.GroupComponentInstances = true;
                    break;
                case MultipleChoiceOptionEnum.No:
                    swFeatureManager.GroupComponentInstances = false;
                    break;
            }
        }

        private void UpdateFeatures(TreeControlItem treeItem, ModelDoc2 model, Status status)
        {
            if (treeItem is null)
            {
                return;
            }

            switch ((swTreeControlItemType_e)treeItem.ObjectType)
            {
                case swTreeControlItemType_e.swFeatureManagerItem_Unsupported:
                    UpdateFeatures(treeItem.GetFirstChild(), model, status);
                    break;
                case swTreeControlItemType_e.swFeatureManagerItem_Feature:
                    Feature feature = (Feature)treeItem.Object;

                    if (ExcludedFeatureTypes.Contains(feature.GetTypeName2()))
                    {
                        UpdateFeatures(treeItem.GetFirstChild(), model, status);
                    }

                    UpdateFeature(feature, model, status);
                    break;
                default:
                    return;
            }

            treeItem.Expanded = false;
            UpdateFeatures(treeItem.GetNext(), model, status);
        }

        private void UpdateGraphics(ModelDoc2 model)
        {
            ModelView modelView = model.ActiveView;

            if (settings.DisplayStyle <= 0)
            {
                modelView.DisplayMode = settings.DisplayStyle;
            }

            switch (settings.EnablePerspectiveView)
            {
                case MultipleChoiceOptionEnum.Yes:
                    modelView.DisplayMode = 10;
                    break;
                case MultipleChoiceOptionEnum.No:
                    modelView.DisplayMode = 11;
                    break;
            }

            if (settings.ImageQuality > 0)
            {
                model.SetTessellationQuality(Convert.ToInt32(settings.ImageQuality));
            }
        }

        private void UpdateSpeedPakConfiguration(ModelDoc2 model, string configurationName)
        {
            Configuration configuration = model.GetConfigurationByName(configurationName);

            if (configuration is null || !configuration.IsSpeedPak())
            {
                return;
            }

            model.ShowConfiguration2(configurationName);

            UpdateCustomProperties(model, configurationName);
            model.EditRebuild3();
            configuration.UpdateSpeedPak();
        }

        private void UpdateUserPreferenceToggles(ModelDoc2 model)
        {
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayTextAtSameSizeAlways, settings.AlwaysDisplayTextSameSize);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayAnnotations, settings.DisplayAnnotations);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayAnnotationsUseAssemblySettings, settings.AnnotationsUseAssemblySettings);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swShowDimensionNames, settings.ShowDimensionNames);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayFeatureDimensions, settings.ShowFeatureDimensions);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayDimXpertDimensions, settings.ShowDimXpertDimensions);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayCosmeticThreads, settings.DisplayCosmeticThreads);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayShadedCosmeticThreads, settings.DisplayShadedCosmeticThreads);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swViewDisplayHideAllTypes, settings.HideAllTypes);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplaySketches, settings.DisplaySketches);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swViewSketchRelations, settings.DisplaySketchRelationships);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayOrigins, settings.DisplayOrigins);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayAxes, settings.DisplayAxis);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayTemporaryAxes, settings.DisplayTemporaryAxis);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayPlanes, settings.DisplayPlanes);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayLiveSections, settings.DisplayLiveSectionPlanes);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayCurves, settings.DisplayCurves);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayCoordSystems, settings.DisplayCoordinateSystems);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayCenterOfMassSymbol, settings.DisplayCenterofMass);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayReferencePoints2, settings.DisplayReferencePoints);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayRoutePoints, settings.DisplayRoutingPoints);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayLights, settings.DisplayLights);
            UpdateUserPreferenceToggle(model, swUserPreferenceToggle_e.swDisplayCameras, settings.DisplayCameras);
        }
    }
}
