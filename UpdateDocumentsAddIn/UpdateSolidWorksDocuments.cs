// <copyright file="UpdateSolidWorksDocuments.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.IO;
using DocumentTypes;
using JSR.NumberGenerator;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Updates SolidWorks documents.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Style", "IDE0010:Add missing cases", Justification = "Multiple Selections that do not require all cases.")]
    public static class UpdateSolidWorksDocuments
    {
        private const string VersionPropertyName = "VersionInfo";
        private static readonly List<string> ExcludedFeatureTypes = new List<string>() { "HistoryFolder", "FavoriteFolder", "SensorFolder", "DocsFolder", "DetailCabinet", "CommentsFolder", "EqnFolder", "Reference", "MateGroup", "MateUpdatePoint", "SolidBodyFolder", "SurfaceBodyFolder", "MaterialFolder", "EnvFolder", "InContextFeatHolder" };

        private static Settings settings;

        /// <summary>
        /// Gets a list of documents that have been processed.
        /// </summary>
        public static List<string> DocumentsProcessed { get; private set; }

        /// <summary>
        /// Gets a list of documents that have been processed that have errors or warnings.
        /// </summary>
        public static List<string> DocumentsWithErrorsAndWarnings { get; private set; }

        /// <summary>
        /// Gets a list of documents that have external references.
        /// </summary>
        public static List<string> DocumentsWithExternalReferences { get; private set; }

        /// <summary>
        /// Gets a list of documents that have multiple configurations.
        /// </summary>
        public static List<string> DocumentsWithMultipleConfigurations { get; private set; }

        /// <summary>
        /// Gets a list of documents that have helical data.
        /// </summary>
        public static List<string> DocumentsWithHelixes { get; private set; }

        /// <summary>
        /// Updates the active documents open in SolidWorks.
        /// </summary>
        /// <param name="settings">Settings defining how to update the documents.</param>
        public static void UpdateActiveDocuments(Settings settings)
        {
            UpdateSolidWorksDocuments.settings = settings;

            DocumentsProcessed = new List<string>();

            if (AddIn.SolidWorks.GetDocumentCount() == 0)
            {
                return;
            }

            foreach (ModelDoc2 model in AddIn.SolidWorks.GetDocuments())
            {
                if (model.Visible && (model.GetType() == (int)swDocumentTypes_e.swDocPART || model.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY))
                {
                    UpdateModel(model);
                }
            }
        }

        /// <summary>
        /// Updates a SolidWorks document.
        /// </summary>
        /// <param name="fileName">Full filepath of the document to update.</param>
        /// <param name="settings">Settings defining how to to update the model.</param>
        public static void UpdateModel(string fileName, Settings settings)
        {
            UpdateSolidWorksDocuments.settings = settings;
            UpdateModel(fileName);
        }

        private static ModelDoc2 ActivateDocument(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }

            int errors = 0;
            ModelDoc2 model = AddIn.SolidWorks.ActivateDoc3(fileName, true, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc, ref errors);

            return model;
        }

        private static bool CheckIfModelVersionIsCurrent(ModelDoc2 model)
        {
            model.Extension.CustomPropertyManager[string.Empty].Get5(VersionPropertyName, false, out string value, out _, out _);
            return value == settings.SettingsKey;
        }

        private static ModelDoc2 OpenDocument(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }

            foreach (ModelDoc2 model in AddIn.SolidWorks.GetDocuments())
            {
                if (model.GetPathName().Equals(fileName, StringComparison.OrdinalIgnoreCase))
                {
                    return model;
                }
            }

            swOpenDocOptions_e openOptions = swOpenDocOptions_e.swOpenDocOptions_Silent;
            int errors = 0;
            int warnings = 0;

            return AddIn.SolidWorks.OpenDoc6(fileName, (int)SolidWorksDocumentTypes.GetSolidWorksDocumentType(Path.GetExtension(fileName)), (int)openOptions, string.Empty, ref errors, ref warnings);
        }

        private static void AddVersionKeyToModel(ModelDoc2 model)
        {
            CustomPropertyManager swCustomPropertyManager = model.Extension.CustomPropertyManager[string.Empty];

            swCustomPropertyManager.Add3(VersionPropertyName, (int)swCustomInfoType_e.swCustomInfoText, settings.SettingsKey, (int)swCustomPropertyAddOption_e.swCustomPropertyOnlyIfNew);
            swCustomPropertyManager.Set2(VersionPropertyName, settings.SettingsKey);
        }

        private static void RemoveAppearancesFromBodiesAndFaces(PartDoc partDoc, string configurationName)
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

        private static void SaveDocument(ModelDoc2 model)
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

            AddIn.SolidWorks.CloseDoc(model.GetPathName());
        }

        private static void ToggleFeatureVisibility(Feature feature, ModelDoc2 model, bool visible)
        {
            feature.Select2(false, 0);

            if (visible)
            {
                model.UnBlankRefGeom();
            }
            else
            {
                model.BlankRefGeom();
            }
        }

        private static void UpdateAnnotations(ModelDoc2 model)
        {
            switch (settings.AlwaysDisplayTextSameSize)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTextAtSameSizeAlways, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTextAtSameSizeAlways, 0, false);
                    break;
            }

            switch (settings.DisplayAnnotations)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAnnotations, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAnnotations, 0, false);
                    break;
            }

            switch (settings.AnnotationsUseAssemblySettings)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAnnotationsUseAssemblySettings, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAnnotationsUseAssemblySettings, 0, false);
                    break;
            }

            switch (settings.ShowDimensionNames)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swShowDimensionNames, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swShowDimensionNames, 0, false);
                    break;
            }

            switch (settings.ShowFeatureDimensions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayFeatureDimensions, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayFeatureDimensions, 0, false);
                    break;
            }

            switch (settings.ShowDimXpertDimensions)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayDimXpertDimensions, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayDimXpertDimensions, 0, false);
                    break;
            }

            switch (settings.DisplayCosmeticThreads)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCosmeticThreads, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCosmeticThreads, 0, false);
                    break;
            }

            switch (settings.DisplayShadedCosmeticThreads)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayShadedCosmeticThreads, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayShadedCosmeticThreads, 0, false);
                    break;
            }

            if (settings.ChangeDraftingStandard && File.Exists(settings.DraftingStandardLocation))
            {
                model.Extension.LoadDraftingStandard(settings.DraftingStandardLocation);
            }
        }

        private static void UpdateAssemblyComponents(AssemblyDoc assembly, string configurationName)
        {
            assembly.ResolveAllLightWeightComponents(true);

            if (assembly.GetComponentCount(true) == 0)
            {
                return;
            }

            foreach (Component2 swComponent in assembly.GetComponents(true))
            {
                if (settings.RemoveAppearancesFromAssemblyComponents)
                {
                    swComponent.RemoveMaterialProperty2((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                    swComponent.RemoveTexture(configurationName);
                }

                if (DocumentsProcessed.Contains(swComponent.GetPathName()))
                {
                    continue;
                }

                if (swComponent.GetModelDoc2() == null)
                {
                    if (settings.UpdateSuppressedAndUloadedComponents)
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

        private static void UpdateConfiguration(ModelDoc2 model, string configurationName)
        {
            model.ShowConfiguration2(configurationName);

            if (model.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY && settings.UpdateAssemblyComponents)
            {
                UpdateAssemblyComponents((AssemblyDoc)model, configurationName);
            }

            UpdateFeatures(model);

            UpdateScene(model);

            if (settings.RemoveAppearancesFromDocument)
            {
                model.Extension.RemoveMaterialProperty((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                model.Extension.RemoveTexture2(configurationName);
            }

            if (model.GetType() == (int)swDocumentTypes_e.swDocPART && (settings.RemoveAppearancesFromBodies || settings.RemoveAppearancesFromFaces))
            {
                RemoveAppearancesFromBodiesAndFaces((PartDoc)model, configurationName);
            }

            UpdateCustomProperties(model, configurationName);

            model.EditRebuild3();
        }

        private static void UpdateConfigurations(ModelDoc2 model)
        {
            switch (model.GetConfigurationCount())
            {
                case 0:
                    return;
                case 1:
                    break;
                default:
                    if (!DocumentsWithMultipleConfigurations.Contains(model.GetPathName()))
                    {
                        DocumentsWithMultipleConfigurations.Add(model.GetPathName());
                    }

                    break;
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
                    UpdateConfiguration(model, configurationName);
                }
            }

            foreach (string configurationName in speedPakConfigurations)
            {
                UpdateSpeedPakConfiguration(model, configurationName);
            }

            model.ShowConfiguration2(activeConfiguration);
        }

        private static void UpdateCustomProperties(ModelDoc2 model, string configurationName)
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

        private static void UpdateFeature(Feature feature, ModelDoc2 model)
        {
            if (feature.ListExternalFileReferencesCount() > 0 && !DocumentsWithExternalReferences.Contains(model.GetPathName()))
            {
                DocumentsWithExternalReferences.Add(model.GetPathName());
            }

            switch (feature.GetTypeName2())
            {
                case "OriginProfileFeature":
                    switch (settings.ShowOrigins)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleFeatureVisibility(feature, model, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleFeatureVisibility(feature, model, false);
                            break;
                    }

                    break;
                case "RefPlane":
                    switch (settings.ShowPlanes)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleFeatureVisibility(feature, model, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleFeatureVisibility(feature, model, false);
                            break;
                    }

                    break;
                case "RefAxis":
                    switch (settings.ShowAxis)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleFeatureVisibility(feature, model, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleFeatureVisibility(feature, model, false);
                            break;
                        default:
                            break;
                    }

                    break;
                case "CoordSys":
                    switch (settings.ShowCoordinateSystems)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleFeatureVisibility(feature, model, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleFeatureVisibility(feature, model, false);
                            break;
                    }

                    break;
                case "RefPoint":
                    switch (settings.ShowReferencePoints)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleFeatureVisibility(feature, model, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleFeatureVisibility(feature, model, false);
                            break;
                    }

                    break;
                case "RoutePoint":
                case "ConnectionPoint":
                    switch (settings.ShowRoutingPoints)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleFeatureVisibility(feature, model, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleFeatureVisibility(feature, model, false);
                            break;
                    }

                    break;
                case "ProfileFeature":
                    feature.Select2(false, 0);
                    switch (settings.ShowSketches)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            model.UnblankSketch();
                            break;
                        case MultipleChoiceOptionEnum.No:
                            model.BlankSketch();
                            break;
                    }

                    break;
                case "RefCurve":
                    switch (settings.ShowCurves)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleFeatureVisibility(feature, model, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleFeatureVisibility(feature, model, false);
                            break;
                    }

                    break;
                case "CenterOfMass":
                    switch (settings.ShowCenterOfMass)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            ToggleFeatureVisibility(feature, model, true);
                            break;
                        case MultipleChoiceOptionEnum.No:
                            ToggleFeatureVisibility(feature, model, false);
                            break;
                    }

                    break;
                case "CosmeticThread":
                    feature.Select2(false, 0);
                    switch (settings.ShowCosmeticThreads)
                    {
                        case MultipleChoiceOptionEnum.Yes:
                            model.ShowCosmeticThread();
                            break;
                        case MultipleChoiceOptionEnum.No:
                            model.HideCosmeticThread();
                            break;
                    }

                    break;
                case "Helix":
                    if (!DocumentsWithHelixes.Contains(model.GetPathName()))
                    {
                        DocumentsWithHelixes.Add(model.GetPathName());
                    }

                    break;
            }

            if (settings.RemoveAppearancesFromFeatures)
            {
                string configurationName = model.ConfigurationManager.ActiveConfiguration.Name;

                feature.RemoveMaterialProperty2((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                feature.RemoveTexture(false, configurationName);
            }
        }

        private static void UpdateFeatureDisplay(ModelDoc2 model)
        {
            switch (settings.HideAllTypes)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swViewDisplayHideAllTypes, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swViewDisplayHideAllTypes, false);
                    break;
            }

            switch (settings.DisplaySketches)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplaySketches, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplaySketches, 0, false);
                    break;
            }

            switch (settings.DisplaySketchRelationships)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swViewSketchRelations, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swViewSketchRelations, 0, false);
                    break;
            }

            switch (settings.DisplayOrigins)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayOrigins, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayOrigins, 0, false);
                    break;
            }

            switch (settings.DisplayAxis)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAxes, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAxes, 0, false);
                    break;
            }

            switch (settings.DisplayTemporaryAxis)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTemporaryAxes, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTemporaryAxes, 0, false);
                    break;
            }

            switch (settings.DisplayPlanes)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayPlanes, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayPlanes, 0, false);
                    break;
            }

            switch (settings.DisplayLiveSectionPlanes)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLiveSections, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLiveSections, 0, false);
                    break;
            }

            switch (settings.DisplayCurves)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCurves, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCurves, 0, false);
                    break;
            }

            switch (settings.DisplayCoordinateSystems)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCoordSystems, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCoordSystems, 0, false);
                    break;
            }

            switch (settings.DisplayCenterofMass)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCenterOfMassSymbol, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCenterOfMassSymbol, 0, false);
                    break;
            }

            switch (settings.DisplayReferencePoints)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayReferencePoints2, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayReferencePoints2, 0, false);
                    break;
            }

            switch (settings.DisplayRoutingPoints)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayRoutePoints, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayRoutePoints, 0, false);
                    break;
            }
        }

        private static void UpdateFeatureManager(ModelDoc2 model)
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

        private static void UpdateFeatures(ModelDoc2 model)
        {
            FeatureManager swFeatureManager = model.FeatureManager;
            UpdateTreeItem(swFeatureManager.GetFeatureTreeRootItem(), model);
        }

        private static void UpdateGraphics(ModelDoc2 model)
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

            switch (settings.DisplayLights)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLights, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLights, 0, false);
                    break;
            }

            switch (settings.DisplayCameras)
            {
                case MultipleChoiceOptionEnum.Yes:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCameras, 0, true);
                    break;
                case MultipleChoiceOptionEnum.No:
                    model.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCameras, 0, false);
                    break;
            }

            if (settings.ImageQuality > 0)
            {
                model.SetTessellationQuality(Convert.ToInt32(settings.ImageQuality));
            }
        }

        private static void UpdateModel(ModelDoc2 model)
        {
            if (model is null)
            {
                return;
            }

            string fileName = model.GetPathName();

            if (DocumentsProcessed.Contains(fileName))
            {
                return;
            }

            if (model.IsOpenedReadOnly())
            {
                if (!DocumentsProcessed.Contains(model.GetPathName()))
                {
                    DocumentsProcessed.Add(fileName);
                }

                return;
            }

            swDocumentTypes_e documentType = (swDocumentTypes_e)model.GetType();

            if (documentType != swDocumentTypes_e.swDocPART && documentType != swDocumentTypes_e.swDocASSEMBLY)
            {
                if (!DocumentsProcessed.Contains(model.GetPathName()))
                {
                    DocumentsProcessed.Add(fileName);
                }

                return;
            }

            if (CheckIfModelVersionIsCurrent(model) && !settings.ForceUpdateAssemblyComponents)
            {
                if (!DocumentsProcessed.Contains(model.GetPathName()))
                {
                    DocumentsProcessed.Add(fileName);
                }

                return;
            }

            ActivateDocument(fileName);

            UpdateCustomProperties(model, string.Empty);

            UpdateFeatureManager(model);

            UpdateAnnotations(model);

            UpdateFeatureDisplay(model);

            UpdateGraphics(model);

            UpdateConfigurations(model);

            model.ShowNamedView2("*Isometric", 7);
            model.ViewZoomtofit2();

            AddVersionKeyToModel(model);

            if (model.Extension.GetWhatsWrongCount() > 0 && !DocumentsWithErrorsAndWarnings.Contains(model.GetPathName()))
            {
                DocumentsWithErrorsAndWarnings.Add(model.GetPathName());
            }

            if (!DocumentsProcessed.Contains(fileName))
            {
                DocumentsProcessed.Add(fileName);
            }

            SaveDocument(model);
        }

        private static void UpdateModel(string fileName)
        {
            if (!File.Exists(fileName) || DocumentsProcessed.Contains(fileName) || new FileInfo(fileName).IsReadOnly)
            {
                return;
            }

            UpdateModel(OpenDocument(fileName));
        }

        private static void UpdateScene(ModelDoc2 model)
        {
            // NOTE: Scenes are display state dependant.
            for (int i = 0; i < model.GetLightSourceCount(); i++)
            {
                model.Extension.SetKeepLightInRenderScene(i, false);
            }

            if (File.Exists(settings.SceneFileLocation))
            {
                model.Extension.InsertScene(settings.SceneFileLocation);
            }
        }

        private static void UpdateSpeedPakConfiguration(ModelDoc2 model, string configurationName)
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

        private static void UpdateTreeItem(TreeControlItem treeControlItem, ModelDoc2 model)
        {
            if (treeControlItem is null)
            {
                return;
            }

            switch ((swTreeControlItemType_e)treeControlItem.ObjectType)
            {
                case swTreeControlItemType_e.swFeatureManagerItem_Unsupported:
                    UpdateTreeItem(treeControlItem.GetFirstChild(), model);
                    break;
                case swTreeControlItemType_e.swFeatureManagerItem_Feature:
                    Feature swFeature = (Feature)treeControlItem.Object;

                    if (ExcludedFeatureTypes.Contains(swFeature.GetTypeName2()))
                    {
                        UpdateTreeItem(treeControlItem.GetFirstChild(), model);
                    }

                    UpdateFeature(swFeature, model);
                    break;
                default:
                    return;
            }

            treeControlItem.Expanded = false;
            UpdateTreeItem(treeControlItem.GetNext(), model);
        }
    }
}
