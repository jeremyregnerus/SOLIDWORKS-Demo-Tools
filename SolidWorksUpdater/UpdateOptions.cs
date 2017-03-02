using BaseObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace SolidWorksUpdater
{
    public class UpdateOptions : NotifyableObject
    {

        #region Properties

        //Reference Geometry Settings

        MultipleChoiceOptionEnum displayOrigins = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum DisplayOrigins
        {
            get { return displayOrigins; }
            set { SetValue(value, ref displayOrigins); }
        }

        MultipleChoiceOptionEnum showOrigins = MultipleChoiceOptionEnum.NoChange;

        public MultipleChoiceOptionEnum ShowOrigins
        {
            get { return showOrigins; }
            set { SetValue(value, ref showOrigins); }
        }

        MultipleChoiceOptionEnum displayPlanes = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum DisplayPlanes
        {
            get { return displayPlanes; }
            set { SetValue(value, ref displayPlanes); }
        }

        MultipleChoiceOptionEnum showPlanes = MultipleChoiceOptionEnum.NoChange;

        public MultipleChoiceOptionEnum ShowPlanes
        {
            get { return showPlanes; }
            set { SetValue(value, ref showPlanes); }
        }

        MultipleChoiceOptionEnum displayAxis = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum DisplayAxis
        {
            get { return displayAxis; }
            set { SetValue(value, ref displayAxis); }
        }

        MultipleChoiceOptionEnum showAxis = MultipleChoiceOptionEnum.NoChange;

        public MultipleChoiceOptionEnum ShowAxis
        {
            get { return showAxis; }
            set { SetValue(value, ref showAxis); }
        }

        MultipleChoiceOptionEnum displayTemporaryAxis = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum DisplayTemporaryAxis
        {
            get { return displayTemporaryAxis; }
            set { SetValue(value, ref displayTemporaryAxis); }
        }

        MultipleChoiceOptionEnum displayCoordinateSystems = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum DisplayCoordinateSystems
        {
            get { return displayCoordinateSystems; }
            set { SetValue(value, ref displayCoordinateSystems); }
        }

        MultipleChoiceOptionEnum showCoordinateSystems = MultipleChoiceOptionEnum.NoChange;

        public MultipleChoiceOptionEnum ShowCoordinateSystems
        {
            get { return showCoordinateSystems; }
            set { SetValue(value, ref showCoordinateSystems); }
        }

        MultipleChoiceOptionEnum displayReferencePoints = MultipleChoiceOptionEnum.NoChange;

        public MultipleChoiceOptionEnum DisplayReferencePoints
        {
            get { return displayReferencePoints; }
            set { SetValue(value, ref displayReferencePoints); }
        }

        MultipleChoiceOptionEnum showReferencePoints = MultipleChoiceOptionEnum.NoChange;

        public MultipleChoiceOptionEnum ShowReferencePoints
        {
            get { return showReferencePoints; }
            set { SetValue(value, ref showReferencePoints); }
        }

        MultipleChoiceOptionEnum displayRoutingPoints = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum DisplayRoutingPoints
        {
            get { return displayRoutingPoints; }
            set { SetValue(value, ref displayRoutingPoints); }
        }

        MultipleChoiceOptionEnum showRoutingPoints = MultipleChoiceOptionEnum.NoChange;

        public MultipleChoiceOptionEnum ShowRoutingPoints
        {
            get { return showRoutingPoints; }
            set { SetValue(value, ref showRoutingPoints); }
        }

        //Model Geometry Settings

        MultipleChoiceOptionEnum displaySketches = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum DisplaySketches
        {
            get { return displaySketches; }
            set { SetValue(value, ref displaySketches); }
        }

        MultipleChoiceOptionEnum showSketches = MultipleChoiceOptionEnum.NoChange;

        public MultipleChoiceOptionEnum ShowSketches
        {
            get { return showSketches; }
            set { SetValue(value, ref showSketches); }
        }

        MultipleChoiceOptionEnum displaySketchRelationships = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum DisplaySketchRelationships
        {
            get { return displaySketchRelationships; }
            set { SetValue(value, ref displaySketchRelationships); }
        }

        MultipleChoiceOptionEnum displayCurves = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum DisplayCurves
        {
            get { return displayCurves; }
            set { SetValue(value, ref displayCurves); }
        }

        MultipleChoiceOptionEnum showCurves = MultipleChoiceOptionEnum.NoChange;

        public MultipleChoiceOptionEnum ShowCurves
        {
            get { return showCurves; }
            set { SetValue(value, ref showCurves); }
        }

        MultipleChoiceOptionEnum displayLiveSectionPlanes = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum DisplayLiveSectionPlanes
        {
            get { return displayLiveSectionPlanes; }
            set { SetValue(value, ref displayLiveSectionPlanes); }
        }

        //Feature Manager Settings

        bool changeFeatureManagerWidth = false;

        public bool ChangeFeatureManagerWidth
        {
            get { return changeFeatureManagerWidth; }
            set { SetValue(value, ref changeFeatureManagerWidth); }
        }

        int featureManagerWidth = 189;

        public int FeatureManagerWidth
        {
            get { return featureManagerWidth; }
            set { SetValue(value, ref featureManagerWidth); }
        }

        bool collapseFlyoutFeatureManagerTree = false;

        public bool CollapseFlyoutFeatureManagerTree
        {
            get { return collapseFlyoutFeatureManagerTree; }
            set { SetValue(value, ref collapseFlyoutFeatureManagerTree); }
        }

        MultipleChoiceOptionEnum showDisplayStateNames = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum ShowDisplayStateNames
        {
            get { return showDisplayStateNames; }
            set { SetValue(value, ref showDisplayStateNames); }
        }

        MultipleChoiceOptionEnum showFeatureNames = MultipleChoiceOptionEnum.Yes;

        public MultipleChoiceOptionEnum ShowFeatureNames
        {
            get { return showFeatureNames; }
            set { SetValue(value, ref showFeatureNames); }
        }

        MultipleChoiceOptionEnum showFeatureDescriptions = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum ShowFeatureDescriptions
        {
            get { return showFeatureDescriptions; }
            set { SetValue(value, ref showFeatureDescriptions); }
        }

        MultipleChoiceOptionEnum showComponentNames = MultipleChoiceOptionEnum.Yes;

        public MultipleChoiceOptionEnum ShowComponentNames
        {
            get { return showComponentNames; }
            set { SetValue(value, ref showComponentNames); }
        }

        MultipleChoiceOptionEnum showComponentDescriptions = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum ShowComponentDescriptions
        {
            get { return showComponentDescriptions; }
            set { SetValue(value, ref showComponentDescriptions); }
        }

        MultipleChoiceOptionEnum showComponentConfigurationNames = MultipleChoiceOptionEnum.Yes;

        public MultipleChoiceOptionEnum ShowComponentConfigurationNames
        {
            get { return showComponentConfigurationNames; }
            set { SetValue(value, ref showComponentConfigurationNames); }
        }

        MultipleChoiceOptionEnum showComponentConfigurationDescriptions = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum ShowComponentConfigurationDescriptions
        {
            get { return showComponentConfigurationDescriptions; }
            set { SetValue(value, ref showComponentConfigurationDescriptions); }
        }

        MultipleChoiceOptionEnum groupComponentsInFeatureManager = MultipleChoiceOptionEnum.NoChange;

        public MultipleChoiceOptionEnum GroupComponentsInFeatureManager
        {
            get { return groupComponentsInFeatureManager; }
            set { SetValue(value, ref groupComponentsInFeatureManager); }
        }

        //Annotation Settings

        MultipleChoiceOptionEnum alwaysDisplayTextSameSize = MultipleChoiceOptionEnum.Yes;

        public MultipleChoiceOptionEnum AlwaysDisplayTextSameSize
        {
            get { return alwaysDisplayTextSameSize; }
            set { SetValue(value, ref alwaysDisplayTextSameSize); }
        }

        MultipleChoiceOptionEnum annotationsUseAssemblySettings = MultipleChoiceOptionEnum.Yes;

        public MultipleChoiceOptionEnum AnnotationsUseAssemblySettings
        {
            get { return annotationsUseAssemblySettings; }
            set { SetValue(value, ref annotationsUseAssemblySettings); }
        }

        MultipleChoiceOptionEnum showDimensionNames = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum ShowDimensionNames
        {
            get { return showDimensionNames; }
            set { SetValue(value, ref showDimensionNames); }
        }

        MultipleChoiceOptionEnum showFeatureDimensions = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum ShowFeatureDimensions
        {
            get { return showFeatureDimensions; }
            set { SetValue(value, ref showFeatureDimensions); }
        }

        MultipleChoiceOptionEnum showDimXpertDimensions = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum ShowDimXpertDimensions
        {
            get { return showDimXpertDimensions; }
            set { SetValue(value, ref showDimXpertDimensions); }
        }

        MultipleChoiceOptionEnum displayCosmeticThreads = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum DisplayCosmeticThreads
        {
            get { return displayCosmeticThreads; }
            set { SetValue(value, ref displayCosmeticThreads); }
        }

        MultipleChoiceOptionEnum showCosmeticThreads = MultipleChoiceOptionEnum.NoChange;

        public MultipleChoiceOptionEnum ShowCosmeticThreads
        {
            get { return showCosmeticThreads; }
            set { SetValue(value, ref showCosmeticThreads); }
        }

        MultipleChoiceOptionEnum displayShadedCosmeticThreads = MultipleChoiceOptionEnum.Yes;

        public MultipleChoiceOptionEnum DisplayShadedCosmeticThreads
        {
            get { return displayShadedCosmeticThreads; }
            set { SetValue(value, ref displayShadedCosmeticThreads); }
        }

        bool changeDrafingStandard = true;

        public bool ChangeDraftingStandard
        {
            get { return changeDrafingStandard; }
            set { SetValue(value, ref changeDrafingStandard); }
        }

        string draftingStandardFile;

        public string DraftingStandardFile
        {
            get { return draftingStandardFile; }
            set { SetValue(value, ref draftingStandardFile); }
        }

        //Appearance Settings

        bool removeAppearancesFromDocuments;

        public bool RemoveAppearancesFromDocuments
        {
            get { return removeAppearancesFromDocuments; }
            set { SetValue(value, ref removeAppearancesFromDocuments); }
        }

        bool removeAppearancesFromAssemblyComponents;

        public bool RemoveAppearancesFromAssemblyComponents
        {
            get { return removeAppearancesFromDocuments; }
            set { SetValue(value, ref removeAppearancesFromAssemblyComponents); }
        }

        bool removeAppearancesFromFeatures;

        public bool RemoveAppearancesFromFeatures
        {
            get { return removeAppearancesFromFeatures; }
            set { SetValue(value, ref removeAppearancesFromFeatures); }
        }

        bool removeAppearancesFromBodies;

        public bool RemoveAppearancesFromBodies
        {
            get { return removeAppearancesFromBodies; }
            set { SetValue(value, ref removeAppearancesFromBodies); }
        }

        bool removeAppearancesFromFaces;

        public bool RemoveAppearancesFromFaces
        {
            get { return removeAppearancesFromFaces; }
            set { SetValue(value, ref removeAppearancesFromFaces); }
        }

        //Scene Settings

        MultipleChoiceOptionEnum displayLights = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum DisplayLights
        {
            get { return displayLights; }
            set { SetValue(value, ref displayLights); }
        }

        MultipleChoiceOptionEnum displayCameras = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum DisplayCameras
        {
            get { return displayCameras; }
            set { SetValue(value, ref displayCameras); }
        }

        bool changeDisplayStyle = true;

        public bool ChangeDisplayStyle
        {
            get { return changeDisplayStyle; }
            set { SetValue(value, ref changeDisplayStyle); }
        }

        int displayStyle = 7;

        public int DisplayStyle
        {
            get { return displayStyle; }
            set { SetValue(value, ref displayStyle); }
        }

        MultipleChoiceOptionEnum perspectiveView = MultipleChoiceOptionEnum.No;

        public MultipleChoiceOptionEnum PerspectiveView
        {
            get { return perspectiveView; }
            set { SetValue(value, ref perspectiveView); }
        }

        bool changeScene = true;

        public bool ChangeScene
        {
            get { return changeScene; }
            set { SetValue(value, ref changeScene); }
        }

        string sceneFile;

        public string SceneFile
        {
            get { return sceneFile; }
            set { SetValue(value, ref sceneFile); }
        }

        //Configuration Settings

        bool changeConfigurationSorting = true;

        public bool ChangeConfigurationSorting
        {
            get { return changeConfigurationSorting; }
            set { SetValue(value, ref changeConfigurationSorting); }
        }

        int configurationSorting = 1;

        public int ConfigurationSorting
        {
            get { return configurationSorting; }
            set { SetValue(value, ref configurationSorting); }
        }

        #endregion

        public string GetOptionsKey(int SolidWorksVersion)
        {
            List<object> options = GetOptions(SolidWorksVersion);
            string optionsString = CompressOptionInformation(options);
            return GetMd5(optionsString);
        }

        private List<object> GetOptions(int SolidWorksVersion)
        {
            List<object> options = new List<object>();

            options.Add(SolidWorksVersion);
            options.Add(System.Reflection.Assembly.GetExecutingAssembly().GetName().Version);

            //Reference Geometry Options
            options.Add(DisplayOrigins);
            options.Add(ShowOrigins);
            options.Add(DisplayPlanes);
            options.Add(ShowPlanes);
            options.Add(DisplayAxis);
            options.Add(ShowAxis);
            options.Add(DisplayTemporaryAxis);
            options.Add(DisplayCoordinateSystems);
            options.Add(ShowCoordinateSystems);
            options.Add(DisplayReferencePoints);
            options.Add(ShowReferencePoints);
            options.Add(DisplayRoutingPoints);
            options.Add(ShowRoutingPoints);

            //Model Geometry Options
            options.Add(DisplaySketches);
            options.Add(ShowSketches);
            options.Add(DisplaySketchRelationships);
            options.Add(DisplayCurves);
            options.Add(ShowCurves);
            options.Add(DisplayLiveSectionPlanes);

            //Feature Manager Options
            options.Add(ChangeFeatureManagerWidth);
            options.Add(FeatureManagerWidth);
            options.Add(ShowFeatureNames);
            options.Add(ShowFeatureDescriptions);
            options.Add(GroupComponentsInFeatureManager);
            options.Add(ShowComponentNames);
            options.Add(ShowComponentDescriptions);
            options.Add(ShowComponentConfigurationNames);
            options.Add(ShowComponentConfigurationDescriptions);
            options.Add(ShowDisplayStateNames);

            //Annotation Options
            options.Add(AlwaysDisplayTextSameSize);
            options.Add(AnnotationsUseAssemblySettings);
            options.Add(ShowDimensionNames);
            options.Add(ShowFeatureDimensions);
            options.Add(ShowDimXpertDimensions);
            options.Add(DisplayCosmeticThreads);
            options.Add(ShowCosmeticThreads);
            options.Add(DisplayShadedCosmeticThreads);
            options.Add(ChangeDraftingStandard);
            options.Add(DraftingStandardFile);

            //Appearance Options
            options.Add(RemoveAppearancesFromDocuments);
            options.Add(RemoveAppearancesFromAssemblyComponents);
            options.Add(RemoveAppearancesFromFeatures);
            options.Add(RemoveAppearancesFromBodies);
            options.Add(RemoveAppearancesFromFaces);

            //Scene Options
            options.Add(DisplayLights);
            options.Add(DisplayCameras);
            options.Add(ChangeDisplayStyle);
            options.Add(DisplayStyle);
            options.Add(PerspectiveView);
            options.Add(ChangeScene);
            options.Add(SceneFile);

            //Copnfiguration Options
            options.Add(ChangeConfigurationSorting);
            options.Add(ConfigurationSorting);

            return options;
        }

        private static string CompressOptionInformation(List<object> options)
        {
            string optionString = string.Empty;

            foreach (var item in options)
            {
                optionString += item.ToString();
            }

            return optionString;
        }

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
