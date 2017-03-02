using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using Prepare_Documents.Base;
using Prepare_Documents.Interfaces;
using System.IO;

namespace Prepare_Documents.SolidWorksTools
{
    public class SolidWorksUpdater : NotifyableObject
    {

        public SolidWorksUpdater(SolidWorksConnector swConnector, ComponentNode masterNode)
        {
            this.swConnector = swConnector;
            this.masterNode = masterNode;
        }

        #region Fields

        SolidWorksConnector swConnector;
        //SldWorks swApp;
        ComponentNode masterNode;

        static readonly List<string> excludedFeatureTypes = new List<string>() { "HistoryFolder", "FavoriteFolder", "SensorFolder", "DocsFolder", "DetailCabinet", "CommentsFolder", "EqnFolder", "Reference", "MateGroup", "MateUpdatePoint", "SolidBodyFolder", "SurfaceBodyFolder", "MaterialFolder", "EnvFolder", "InContextFeatHolder" };

        #endregion

        #region Properties



        #endregion

        #region Node Actions

        public void UpdateSolidWorksFiles()
        {
            if (!swConnector.IsLoaded)
            {
                if (!swConnector.GetSolidWorks(true)) return;
            }

            UpdateChildNodes(masterNode);
            Message = string.Format("Finished updating {0} component nodes", masterNode.Count);
        }

        private void UpdateChildNodes(ComponentNode parentNode)
        {
            foreach (ComponentNode childNode in parentNode.Components)
            {
                UpdateNode(childNode, parentNode);
            }
        }

        private void UpdateNode(ComponentNode node, ComponentNode parentNode)
        {
            //check if node is Virtual
            //need to open the parent
            //this file will be left open and closed later
            if (node.IsVirtual) OpenVirtualComponentParent(parentNode);

            //process children first
            UpdateChildNodes(node);

            //if the node is already processed, ignore it
            if (!node.IsChecked) return;

            UpdateModelDoc(swConnector.OpenModelDoc(node.FilePath, node.ConfigurationName), node);
        }

        #endregion

        #region SolidWorks Updates

        private void CheckAllConfigsUpdated(ModelDoc2 swModelDoc)
        {
            //assume all the configurations have been updated initially
            bool allUpdated = true;

            //check each configuration
            foreach (string configName in swModelDoc.GetConfigurationNames())
            {
                string value;
                string referencedValue;
                bool wasResolved;

                //get the version info for this configuration
                swModelDoc.Extension.CustomPropertyManager[configName].Get5(Properties.Settings.Default.VersionProperty, false, out value, out referencedValue, out wasResolved);
                //if the configuration is not updated
                if (value != Properties.Settings.Default.Version)
                {
                    //all updated will be false
                    allUpdated = false;
                    //exit checking as only one false is needed
                    continue;
                }
            }

            //if all of the configurations are updated, add the custom property information to the top level assembly
            if (allUpdated) swModelDoc.Extension.CustomPropertyManager[""].Add3(Properties.Settings.Default.VersionProperty, (int)swCustomInfoType_e.swCustomInfoText, Properties.Settings.Default.Version, (int)swCustomPropertyAddOption_e.swCustomPropertyReplaceValue);
        }

        private void OpenVirtualComponentParent(ComponentNode virtualNodeParent)
        {
            //this will open the parent assembly
            //this will be left open until it is later updated itself
            //because of this, we need to check the assembly node
            AssemblyDoc swAssembly = (AssemblyDoc)swConnector.OpenModelDoc(virtualNodeParent.FilePath, virtualNodeParent.ConfigurationName);
            virtualNodeParent.IsChecked = true;

            //need to update the filepaths of all of the virtual components within the assembly
            //these filepaths are random and changed each time the assembly is open
            //cycle through each childnode within the parent
            foreach (ComponentNode node in virtualNodeParent.Components)
            {
                //if the child is a virtual component
                if (node.IsVirtual)
                {
                    //look through all of the components within the assembly
                    foreach (Component2 swComponent in swAssembly.GetComponents(true))
                    {
                        //if the name of the component matches the document name of the child
                        if (Compare(swComponent.Name, node.DocumentName))
                        {
                            //update the filepath for this session
                            node.FilePath = swComponent.GetPathName();
                            //exit this child loop and go on to the next
                            continue;
                        }
                    }
                }
            }
        }

        private void RemoveAppearancesFromComponents(AssemblyDoc swAssembly, string configurationName)
        {
            if (swAssembly.GetComponentCount(false) > 0)
            {
                foreach (Component2 swComponent in swAssembly.GetComponents(false))
                {
                    swComponent.RemoveMaterialProperty2((int)swInConfigurationOpts_e.swThisConfiguration, configurationName);
                    swComponent.RemoveTexture(configurationName);
                }
            }
        }

        private void RemoveAppearancesFromBodiesAndFaces(PartDoc swPartDoc, string configurationName)
        {
            foreach (Body2 swBody in swPartDoc.GetBodies2((int)swBodyType_e.swAllBodies, false))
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

        private void ToggleReferenceFeatureVisibility(Feature swFeature, ModelDoc2 swModelDoc, bool visible)
        {
            swFeature.Select2(false, 0);
            if (visible)
            {
                swModelDoc.UnBlankRefGeom();
            }
            else
            {
                swModelDoc.BlankRefGeom();
            }
        }

        private void UpdateActiveConfiguration(ModelDoc2 swModelDoc)
        {
            Configuration swConfiguration = swModelDoc.ConfigurationManager.ActiveConfiguration;

            //check if the configuration is a speedpak
            if (swConfiguration.IsSpeedPak())
            {
                //activate its parent configuration
                swModelDoc.ShowConfiguration2(swConfiguration.GetParent().Name);
                //then update that configuration first
                UpdateActiveConfiguration(swModelDoc);
                //when that finishes, re-activate this configuration
                swModelDoc.ShowConfiguration2(swConfiguration.Name);
                //update the speedpak
                swConfiguration.UpdateSpeedPak();
            }

            //Update all features in the tree in regards to their display and appearances
            UpdateFeatures(swModelDoc);

            //appearances, features, scenes
            if (Properties.Settings.Default.RemoveAppearancesFromDocuments)
            {
                swModelDoc.Extension.RemoveMaterialProperty((int)swInConfigurationOpts_e.swThisConfiguration, swConfiguration.Name);
                swModelDoc.Extension.RemoveTexture2(swConfiguration.Name);
            }

            if (swModelDoc.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY && Properties.Settings.Default.RemoveAppearancesFromComponents && !swConfiguration.IsSpeedPak())
            {
                RemoveAppearancesFromComponents((AssemblyDoc)swModelDoc, swConfiguration.Name);
            }
            else if (swModelDoc.GetType() == (int)swDocumentTypes_e.swDocPART && (Properties.Settings.Default.RemoveAppearancesFromBodies || Properties.Settings.Default.RemoveAppearancesFromFaces))
            {
                RemoveAppearancesFromBodiesAndFaces((PartDoc)swModelDoc, swConfiguration.Name);
            }

            //add the custom property for the version
            swModelDoc.Extension.CustomPropertyManager[swConfiguration.Name].Add3(Properties.Settings.Default.VersionProperty, (int)swCustomInfoType_e.swCustomInfoText, Properties.Settings.Default.Version, (int)swCustomPropertyAddOption_e.swCustomPropertyReplaceValue);

            //rebuild the document
            swModelDoc.ForceRebuild3(true);
        }

        private void UpdateAnnotationDisplay(ModelDoc2 swModelDoc)
        {
            switch (Properties.Settings.Default.AlwaysDisplayTextSameSize)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTextAtSameSizeAlways, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTextAtSameSizeAlways, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.AnnotationsUseAssemblySettings)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAnnotationsUseAssemblySettings, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAnnotationsUseAssemblySettings, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.ShowDimensionNames)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swShowDimensionNames, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swShowDimensionNames, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.ShowFeatureDimensions)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayFeatureDimensions, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayFeatureDimensions, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.ShowDimXpertDimensions)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayDimXpertDimensions, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayDimXpertDimensions, 0, false);
                    break;
            }

            //Visibility of Cosmetic Threads needs to be switched when Toggling Feature Manager Tree Items

            switch (Properties.Settings.Default.DisplayCosmeticThreads)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCosmeticThreads, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCosmeticThreads, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.ShadedCosmeticThreads)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayShadedCosmeticThreads, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayShadedCosmeticThreads, 0, false);
                    break;
            }

            if (Properties.Settings.Default.ChangeDraftingStandard && File.Exists(Properties.Settings.Default.DraftingStandardFile)) swModelDoc.Extension.LoadDraftingStandard(Properties.Settings.Default.DraftingStandardFile);

        }

        private void UpdateConfigurations(ModelDoc2 swModelDoc, ComponentNode node)
        {
            //check if configuration sorting is enabled, if so, sort them by setting
            if (Properties.Settings.Default.SortConfigurations) swModelDoc.ConfigurationManager.SortConfigurationTree(Properties.Settings.Default.ConfigurationSorting);

            //get a list of all the configurations in the document
            List<string> configurations = new List<string>(swModelDoc.GetConfigurationNames());

            //if configurations are ignored
            if (Properties.Settings.Default.IgnoreConfigurations)
            {
                //update each configuration
                foreach (string configurationName in configurations)
                {
                    swModelDoc.ShowConfiguration2(configurationName);
                    UpdateActiveConfiguration(swModelDoc);
                }
            }
            else
            {
                //if the current configuration name does not exist
                if (!configurations.Contains(node.ConfigurationName))
                {
                    //look for a matching configuration ID
                    foreach (string configName in configurations)
                    {
                        //get the config
                        Configuration swConfig = swModelDoc.GetConfigurationByName(configName);
                        //check if the ID matches
                        if (swConfig.GetID() == node.ConfigurationId)
                        {
                            //if it does, change the node's configuration name
                            node.ConfigurationName = swConfig.Name;
                            continue;
                        }
                    }

                    //verify the name has been changed to a valid configuration name, if not, use the active configuration name
                    if (!configurations.Contains(node.ConfigurationName)) node.ConfigurationName = swModelDoc.ConfigurationManager.ActiveConfiguration.Name;
                }

                //show the configuration
                swModelDoc.ShowConfiguration2(node.ConfigurationName);
                //update the model using this configuration
                UpdateActiveConfiguration(swModelDoc);
            }
        }

        private void UpdateFeature(Feature swFeature, ModelDoc2 swModelDoc)
        {
            switch (swFeature.GetTypeName2())
            {
                case "OriginProfileFeature":
                    switch (Properties.Settings.Default.ShowOrigins)
                    {
                        case OptionChoiceEnum.On:
                            ToggleReferenceFeatureVisibility(swFeature, swModelDoc, true);
                            break;
                        case OptionChoiceEnum.Off:
                            ToggleReferenceFeatureVisibility(swFeature, swModelDoc, false);
                            break;
                    }
                    break;
                case "RefPlane":
                    switch (Properties.Settings.Default.ShowPlanes)
                    {
                        case OptionChoiceEnum.On:
                            ToggleReferenceFeatureVisibility(swFeature, swModelDoc, true);
                            break;
                        case OptionChoiceEnum.Off:
                            ToggleReferenceFeatureVisibility(swFeature, swModelDoc, false);
                            break;
                    }
                    break;
                case "RefAxis":
                    switch (Properties.Settings.Default.ShowAxis)
                    {
                        case OptionChoiceEnum.On:
                            ToggleReferenceFeatureVisibility(swFeature, swModelDoc, true);
                            break;
                        case OptionChoiceEnum.Off:
                            ToggleReferenceFeatureVisibility(swFeature, swModelDoc, false);
                            break;
                        default:
                            break;
                    }
                    break;
                case "CoordSys":
                    switch (Properties.Settings.Default.ShowCoordinateSystems)
                    {
                        case OptionChoiceEnum.On:
                            ToggleReferenceFeatureVisibility(swFeature, swModelDoc, true);
                            break;
                        case OptionChoiceEnum.Off:
                            ToggleReferenceFeatureVisibility(swFeature, swModelDoc, false);
                            break;
                    }
                    break;
                case "RefPoint":
                    switch (Properties.Settings.Default.ShowReferencePoints)
                    {
                        case OptionChoiceEnum.On:
                            ToggleReferenceFeatureVisibility(swFeature, swModelDoc, true);
                            break;
                        case OptionChoiceEnum.Off:
                            ToggleReferenceFeatureVisibility(swFeature, swModelDoc, false);
                            break;
                    }
                    break;
                case "RoutePoint":
                case "ConnectionPoint":
                    switch (Properties.Settings.Default.ShowRoutingPoints)
                    {
                        case OptionChoiceEnum.On:
                            ToggleReferenceFeatureVisibility(swFeature, swModelDoc, true);
                            break;
                        case OptionChoiceEnum.Off:
                            ToggleReferenceFeatureVisibility(swFeature, swModelDoc, false);
                            break;
                    }
                    break;
                case "ProfileFeature":
                    swFeature.Select2(false, 0);
                    switch (Properties.Settings.Default.ShowSketches)
                    {
                        case OptionChoiceEnum.On:
                            swModelDoc.UnblankSketch();
                            break;
                        case OptionChoiceEnum.Off:
                            swModelDoc.BlankSketch();
                            break;
                    }
                    break;
                case "RefCurve":
                    switch (Properties.Settings.Default.ShowCurves)
                    {
                        case OptionChoiceEnum.On:
                            ToggleReferenceFeatureVisibility(swFeature, swModelDoc, true);
                            break;
                        case OptionChoiceEnum.Off:
                            ToggleReferenceFeatureVisibility(swFeature, swModelDoc, false);
                            break;
                    }
                    break;
                case "CosmeticThread":
                    swFeature.Select2(false, 0);
                    switch (Properties.Settings.Default.ShowCosmeticThreads)
                    {
                        case OptionChoiceEnum.On:
                            swModelDoc.ShowCosmeticThread();
                            break;
                        case OptionChoiceEnum.Off:
                            swModelDoc.HideCosmeticThread();
                            break;
                    }
                    break;
            }

            if (Properties.Settings.Default.RemoveAppearancesFromFeaures)
            {
                swFeature.RemoveMaterialProperty2((int)swInConfigurationOpts_e.swThisConfiguration, swModelDoc.ConfigurationManager.ActiveConfiguration.Name);
                swFeature.RemoveTexture(false, swModelDoc.ConfigurationManager.ActiveConfiguration.Name);
            }
        }

        private void UpdateFeatureManagerDisplay(ModelDoc2 swModelDoc)
        {
            if (Properties.Settings.Default.ChangeFeatureManagerWidth) swModelDoc.SetFeatureManagerWidth(Convert.ToInt32(Properties.Settings.Default.FeatureManagerWidth));

            FeatureManager swFeatureManager = swModelDoc.FeatureManager;

            switch (Properties.Settings.Default.ShowFeatureNames)
            {
                case OptionChoiceEnum.On:
                    swFeatureManager.ShowFeatureName = true;
                    break;
                case OptionChoiceEnum.Off:
                    swFeatureManager.ShowFeatureName = false;
                    break;
            }

            switch (Properties.Settings.Default.ShowFeatureDescription)
            {
                case OptionChoiceEnum.On:
                    swFeatureManager.ShowFeatureDescription = true;
                    break;
                case OptionChoiceEnum.Off:
                    swFeatureManager.ShowFeatureDescription = false;
                    break;
            }

            switch (Properties.Settings.Default.GroupComponentInstances)
            {
                case OptionChoiceEnum.On:
                    swFeatureManager.GroupComponentInstances = true;
                    break;
                case OptionChoiceEnum.Off:
                    swFeatureManager.GroupComponentInstances = false;
                    break;
            }

            switch (Properties.Settings.Default.ShowComponentNames)
            {
                case OptionChoiceEnum.On:
                    swFeatureManager.ShowComponentNames = true;
                    break;
                case OptionChoiceEnum.Off:
                    swFeatureManager.ShowComponentNames = false;
                    break;
            }

            switch (Properties.Settings.Default.ShowComponentDescriptions)
            {
                case OptionChoiceEnum.On:
                    swFeatureManager.ShowComponentDescriptions = true;
                    break;
                case OptionChoiceEnum.Off:
                    swFeatureManager.ShowComponentDescriptions = false;
                    break;
            }

            switch (Properties.Settings.Default.ShowComponentConfigurationNames)
            {
                case OptionChoiceEnum.On:
                    swFeatureManager.ShowComponentConfigurationNames = true;
                    break;
                case OptionChoiceEnum.Off:
                    swFeatureManager.ShowComponentConfigurationNames = false;
                    break;
            }

            switch (Properties.Settings.Default.ShowComponentConfigurationDescriptions)
            {
                case OptionChoiceEnum.On:
                    swFeatureManager.ShowComponentConfigurationDescriptions = true;
                    break;
                case OptionChoiceEnum.Off:
                    swFeatureManager.ShowComponentConfigurationDescriptions = false;
                    break;
            }

            switch (Properties.Settings.Default.ShowDisplayStateNames)
            {
                case OptionChoiceEnum.On:
                    swFeatureManager.ShowDisplayStateNames = true;
                    break;
                case OptionChoiceEnum.Off:
                    swFeatureManager.ShowDisplayStateNames = false;
                    break;
            }

        }

        private void UpdateFeatures(ModelDoc2 swModelDoc)
        {
            FeatureManager swFeatureManager = swModelDoc.FeatureManager;
            UpdateFeatures(swFeatureManager.GetFeatureTreeRootItem(), swModelDoc);
        }

        private void UpdateFeatures(TreeControlItem swTreeItem, ModelDoc2 swModelDoc)
        {
            //TODO: Look at a smarter way to walk the FMT, there is no need to select every feature
            if (swTreeItem == null) return;

            switch ((swTreeControlItemType_e)swTreeItem.ObjectType)
            {
                case swTreeControlItemType_e.swFeatureManagerItem_Unsupported:
                    UpdateFeatures(swTreeItem.GetFirstChild(), swModelDoc);
                    break;
                case swTreeControlItemType_e.swFeatureManagerItem_Feature:
                    Feature swFeature = (Feature)swTreeItem.Object;

                    if (excludedFeatureTypes.Contains(swFeature.GetTypeName2())) UpdateFeatures(swTreeItem.GetFirstChild(), swModelDoc);

                    UpdateFeature(swFeature, swModelDoc);
                    break;
            }

            swTreeItem.Expanded = false;
            UpdateFeatures(swTreeItem.GetNext(), swModelDoc);
        }

        private void UpdateModelDoc(ModelDoc2 swModelDoc, ComponentNode node)
        {
            //if the ModelDoc is nothing, set the node to warning, and exit
            if (swModelDoc == null)
            {
                node.HasErrors = true;
                node.IsChecked = false;
                return;
            }

            //if the document is opened readonly, and not set by filesystem
            if (swModelDoc.IsOpenedReadOnly())
            {
                //try to get read only access
                swModelDoc.SetReadOnlyState(false);

                //if the model is still read only
                if (swModelDoc.IsOpenedReadOnly())
                {
                    //for some reason the file wasn't flagged as read-only but was and could not get access
                    node.HasErrors = true;
                    node.IsChecked = false;

                    //close the document
                    swConnector.CloseModelDoc(swModelDoc, false, false);
                    return;
                }
            }

            //notify that the update process has started for this document
            Message = string.Format("Updating {0}", node.Description);

            //Update the Display of Reference Geometry
            UpdateReferenceGeometryDisplay(swModelDoc);

            //Update the Display of Model Items
            UpdateModelGeometryDisplay(swModelDoc);

            //Update the Display of Feature Manager Items
            UpdateFeatureManagerDisplay(swModelDoc);

            //Update the Display of Annotation Items
            UpdateAnnotationDisplay(swModelDoc);

            //Update and Perform Configuration Specific Updated
            //Appearances are handled per configuration, in case display states are being used per configuration
            UpdateConfigurations(swModelDoc, node);

            //Update the Scene Display
            UpdateScene(swModelDoc);

            //check if all of the configurations have been updated
            CheckAllConfigsUpdated(swModelDoc);

            //change the view orientation and Zoom to Fit before saving
            swModelDoc.ShowNamedView2("*Isometric", 7);
            swModelDoc.ViewZoomtofit2();

            node.IsChecked = !swConnector.CloseModelDoc(swModelDoc, true, true);
        }

        private void UpdateModelGeometryDisplay(ModelDoc2 swModelDoc)
        {
            switch (Properties.Settings.Default.DisplaySketches)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplaySketches, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplaySketches, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.DisplaySketchRelationships)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swViewSketchRelations, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swViewSketchRelations, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.DisplayCurves)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCurves, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCurves, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.DisplayLiveSectionPlanes)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLiveSections, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLiveSections, 0, false);
                    break;
            }
        }

        private void UpdateReferenceGeometryDisplay(ModelDoc2 swModelDoc)
        {
            switch (Properties.Settings.Default.DisplayOrigins)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayOrigins, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayOrigins, 0, false);
                    break;
            }

            //Visibility of individual Origins is switched with UpdateFeatureManagerTree

            switch (Properties.Settings.Default.DisplayPlanes)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayPlanes, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayPlanes, 0, false);
                    break;
            }

            //Visibility of individual Planes is switched with UpdateFeatureManagerTree

            switch (Properties.Settings.Default.DisplayAxis)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAxes, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayAxes, 0, false);
                    break;
            }

            //Visibility of individual Axis is switched with UpdateFeatureManagerTree

            switch (Properties.Settings.Default.DisplayTemporaryAxis)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTemporaryAxes, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayTemporaryAxes, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.DisplayCoordinateSystems)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCoordSystems, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCoordSystems, 0, false);
                    break;
            }

            //Visibility of individual Coordinate Systems is switched with UpdateFeatureManagerTree

            switch (Properties.Settings.Default.DisplayReferencePoints)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayReferencePoints2, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayReferencePoints2, 0, false);
                    break;
            }

            //Visibility of individual ReferencePoints is switched with UpdateFeatureManagerTree

            switch (Properties.Settings.Default.DisplayRoutingPoints)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayRoutePoints, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayRoutePoints, 0, false);
                    break;
            }

            //Visibility of individual Route Points is switched with UpdateFeatureManagerTree

        }

        private void UpdateScene(ModelDoc2 swModelDoc)
        {
            //change the option to keep lights when scene changes to off for all lights
            //this ensures that lights that are not part of a scene are removed
            for (int i = 0; i < swModelDoc.GetLightSourceCount() - 1; i++)
            {
                swModelDoc.Extension.SetKeepLightInRenderScene(i, false);
            }

            //if a new scene has been specified, replace it with the specified scene
            if (Properties.Settings.Default.ChangeScene && File.Exists(Properties.Settings.Default.SceneLocation)) swModelDoc.Extension.InsertScene(Properties.Settings.Default.SceneLocation);

            //if the option to change the display style is enabled
            if (Properties.Settings.Default.ChangeDisplayStyle)
            {
                //change it
                ModelView swModelView = swModelDoc.ActiveView;
                swModelView.DisplayMode = Properties.Settings.Default.DisplayStyle;
            }

            switch (Properties.Settings.Default.DisplayLights)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLights, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayLights, 0, false);
                    break;
            }

            switch (Properties.Settings.Default.DisplayCameras)
            {
                case OptionChoiceEnum.On:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCameras, 0, true);
                    break;
                case OptionChoiceEnum.Off:
                    swModelDoc.Extension.SetUserPreferenceToggle((int)swUserPreferenceToggle_e.swDisplayCameras, 0, false);
                    break;
            }

        }

        #endregion

    }
}
