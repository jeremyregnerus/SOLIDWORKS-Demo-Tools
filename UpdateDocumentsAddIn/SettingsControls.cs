using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Windows;

namespace UpdateDocumentsAddIn
{
    public static class SettingsControls
    {
        private static readonly string currentDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        private static readonly string configurationFile = Path.Combine(currentDirectory, "UpdateDocumentsAddIn.dll.config");
        private static readonly string configurationFilter = "Configuration File (*.config)|*.config";


        public static void ImportSettings()
        {
            try
            {
                OpenFileDialog d = new OpenFileDialog { Title = "Import Settings", Filter = configurationFilter, Multiselect = false, CheckFileExists = true };

                if ((bool)d.ShowDialog())
                {
                    File.Copy(d.FileName, configurationFile, true);
                    Properties.Settings.Default.Reload();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Failed to Import Settings", "Import Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static void ExportSettings()
        {
            try
            {
                SaveFileDialog d = new SaveFileDialog { Title = "Export Settings", Filter = configurationFilter };

                if ((bool)d.ShowDialog())
                {
                    Properties.Settings.Default.Save();
                    File.Copy(configurationFile, d.FileName, true);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Failed to Export Settings" + System.Environment.NewLine + configurationFile, "Export Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static void ResetSettings()
        {
            try
            {
                if (MessageBox.Show("Are you sure you want to reset the default settings?", "Reset Default Settings", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    Properties.Settings.Default.Reset();
                    SetDefaultFilePaths();
                    Properties.Settings.Default.Save();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Failed to restore default settings", "Reset Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public static void SetDefaultFilePaths()
        {
            if (string.IsNullOrEmpty(Properties.Settings.Default.SceneFile) || !File.Exists(Properties.Settings.Default.SceneFile)) Properties.Settings.Default.SceneFile = Path.Combine(currentDirectory, "Demo.p2s");
            if (string.IsNullOrEmpty(Properties.Settings.Default.DraftingStandardFile) || !File.Exists(Properties.Settings.Default.DraftingStandardFile)) Properties.Settings.Default.DraftingStandardFile = Path.Combine(currentDirectory, "ANSI Modified - Metric.sldstd");
        }

        /// <summary>
        /// Generates an MD5 hash based on setting unique to each document
        /// </summary>
        /// <param name="SolidWorksVersion">SolidWorks application version</param>
        /// <returns>MD5 Hash representing the document specific settings</returns>
        public static string GetUpdateKey(int SolidWorksVersion)
        {
            List<object> options = new List<object>();
            options.Add(SolidWorksVersion);
            options.Add(Assembly.GetExecutingAssembly().GetName().Version);

            //Reference Geometry Settings
            options.Add(Properties.Settings.Default.DisplayOrigins);
            options.Add(Properties.Settings.Default.DisplayPlanes);
            options.Add(Properties.Settings.Default.DisplayAxis);
            options.Add(Properties.Settings.Default.DisplayTemporaryAxis);
            options.Add(Properties.Settings.Default.DisplayCoordinateSystems);
            options.Add(Properties.Settings.Default.DisplayReferencePoints);
            options.Add(Properties.Settings.Default.DisplayRoutingPoints);

            //Model Geometry Settings
            options.Add(Properties.Settings.Default.DisplaySketches);
            options.Add(Properties.Settings.Default.DisplaySketchRelations);
            options.Add(Properties.Settings.Default.DisplayCurves);
            options.Add(Properties.Settings.Default.DisplayLiveSectionPlanes);

            //Feature Manager Settings
            options.Add(Properties.Settings.Default.ChangeFeatureManagerWidth);
            options.Add(Properties.Settings.Default.FeatureManagerWidth);
            options.Add(Properties.Settings.Default.ShowFeatureNames);
            options.Add(Properties.Settings.Default.ShowFeatureDescriptions);
            options.Add(Properties.Settings.Default.GroupComponentsInAssemblyTree);
            options.Add(Properties.Settings.Default.ShowComponentNames);
            options.Add(Properties.Settings.Default.ShowComponentDescriptions);
            options.Add(Properties.Settings.Default.ShowComponentConfigurationNames);
            options.Add(Properties.Settings.Default.ShowComponentConfigurationDescriptions);
            options.Add(Properties.Settings.Default.ShowDisplayStateNames);
            options.Add(Properties.Settings.Default.ShowFlatTreeView);

            //Annotation Settings
            options.Add(Properties.Settings.Default.AlwaysDisplayTextSameSize);
            options.Add(Properties.Settings.Default.AnnotationsUseAssemblySettings);
            options.Add(Properties.Settings.Default.ShowDimensionNames);
            options.Add(Properties.Settings.Default.ShowFeatureDimensions);
            options.Add(Properties.Settings.Default.ShowDimXpertDimensions);
            options.Add(Properties.Settings.Default.DisplayCosmeticThreads);
            options.Add(Properties.Settings.Default.ShowCosmeticThreads);
            options.Add(Properties.Settings.Default.DisplayShadedCosmeticThreads);
            options.Add(Properties.Settings.Default.ChangeDraftingStandard);
            options.Add(Properties.Settings.Default.DraftingStandardFile);

            //Scene Settings
            options.Add(Properties.Settings.Default.DisplayLights);
            options.Add(Properties.Settings.Default.DisplayCameras);
            options.Add(Properties.Settings.Default.ChangeDisplayStyle);
            options.Add(Properties.Settings.Default.DisplayStyle);
            options.Add(Properties.Settings.Default.PerspectiveView);

            //Copnfiguration Settings
            options.Add(Properties.Settings.Default.ChangeConfigurationSorting);
            options.Add(Properties.Settings.Default.ConfigurationSorting);

            //Reference Geometry Settings
            options.Add(Properties.Settings.Default.ShowOrigins);
            options.Add(Properties.Settings.Default.ShowPlanes);
            options.Add(Properties.Settings.Default.ShowAxis);
            options.Add(Properties.Settings.Default.ShowCoordinateSystems);
            options.Add(Properties.Settings.Default.ShowReferencePoints);
            options.Add(Properties.Settings.Default.ShowRoutingPoints);

            //Model Geometry Settings
            options.Add(Properties.Settings.Default.ShowSketches);
            options.Add(Properties.Settings.Default.ShowCurves);

            //Appearance Settings
            options.Add(Properties.Settings.Default.RemoveAppearancesFromDocument);
            options.Add(Properties.Settings.Default.RemoveAppearancesFromAssemblyComponents);
            options.Add(Properties.Settings.Default.RemoveAppearancesFromFeatures);
            options.Add(Properties.Settings.Default.RemoveAppearancesFromBodies);
            options.Add(Properties.Settings.Default.RemoveAppearancesFromFaces);

            //Scene Settings
            options.Add(Properties.Settings.Default.ChangeScene);
            options.Add(Properties.Settings.Default.SceneFile);

            return GetMd5(CompressOptionInformation(options));
        }

        public static string GetDocumentUpdateKey(int SolidWorksVersion)
        {
            List<object> options = new List<object>();
            options.Add(SolidWorksVersion);
            options.Add(Assembly.GetExecutingAssembly().GetName().Version);

            //Reference Geometry Settings
            options.Add(Properties.Settings.Default.DisplayOrigins);
            options.Add(Properties.Settings.Default.DisplayPlanes);
            options.Add(Properties.Settings.Default.DisplayAxis);
            options.Add(Properties.Settings.Default.DisplayTemporaryAxis);
            options.Add(Properties.Settings.Default.DisplayCoordinateSystems);
            options.Add(Properties.Settings.Default.DisplayReferencePoints);
            options.Add(Properties.Settings.Default.DisplayRoutingPoints);

            //Model Geometry Settings
            options.Add(Properties.Settings.Default.DisplaySketches);
            options.Add(Properties.Settings.Default.DisplaySketchRelations);
            options.Add(Properties.Settings.Default.DisplayCurves);
            options.Add(Properties.Settings.Default.DisplayLiveSectionPlanes);

            //Feature Manager Settings
            options.Add(Properties.Settings.Default.ChangeFeatureManagerWidth);
            options.Add(Properties.Settings.Default.FeatureManagerWidth);
            options.Add(Properties.Settings.Default.ShowFeatureNames);
            options.Add(Properties.Settings.Default.ShowFeatureDescriptions);
            options.Add(Properties.Settings.Default.GroupComponentsInAssemblyTree);
            options.Add(Properties.Settings.Default.ShowComponentNames);
            options.Add(Properties.Settings.Default.ShowComponentDescriptions);
            options.Add(Properties.Settings.Default.ShowComponentConfigurationNames);
            options.Add(Properties.Settings.Default.ShowComponentConfigurationDescriptions);
            options.Add(Properties.Settings.Default.ShowDisplayStateNames);
            options.Add(Properties.Settings.Default.ShowFlatTreeView);

            //Annotation Settings
            options.Add(Properties.Settings.Default.AlwaysDisplayTextSameSize);
            options.Add(Properties.Settings.Default.AnnotationsUseAssemblySettings);
            options.Add(Properties.Settings.Default.ShowDimensionNames);
            options.Add(Properties.Settings.Default.ShowFeatureDimensions);
            options.Add(Properties.Settings.Default.ShowDimXpertDimensions);
            options.Add(Properties.Settings.Default.DisplayCosmeticThreads);
            options.Add(Properties.Settings.Default.ShowCosmeticThreads);
            options.Add(Properties.Settings.Default.DisplayShadedCosmeticThreads);
            options.Add(Properties.Settings.Default.ChangeDraftingStandard);
            options.Add(Properties.Settings.Default.DraftingStandardFile);

            return GetMd5(CompressOptionInformation(options));
        }

        public static string GetConfigurationVersionKey(int SolidWorksVersion)
        {
            List<object> options = new List<object>();
            options.Add(SolidWorksVersion);
            options.Add(Assembly.GetExecutingAssembly().GetName().Version);

            //Scene Settings
            options.Add(Properties.Settings.Default.DisplayLights);
            options.Add(Properties.Settings.Default.DisplayCameras);
            options.Add(Properties.Settings.Default.ChangeDisplayStyle);
            options.Add(Properties.Settings.Default.DisplayStyle);
            options.Add(Properties.Settings.Default.PerspectiveView);

            //Copnfiguration Settings
            options.Add(Properties.Settings.Default.ChangeConfigurationSorting);
            options.Add(Properties.Settings.Default.ConfigurationSorting);

            //Reference Geometry Settings
            options.Add(Properties.Settings.Default.ShowOrigins);
            options.Add(Properties.Settings.Default.ShowPlanes);
            options.Add(Properties.Settings.Default.ShowAxis);
            options.Add(Properties.Settings.Default.ShowCoordinateSystems);
            options.Add(Properties.Settings.Default.ShowReferencePoints);
            options.Add(Properties.Settings.Default.ShowRoutingPoints);

            //Model Geometry Settings
            options.Add(Properties.Settings.Default.ShowSketches);
            options.Add(Properties.Settings.Default.ShowCurves);

            //Appearance Settings
            options.Add(Properties.Settings.Default.RemoveAppearancesFromDocument);
            options.Add(Properties.Settings.Default.RemoveAppearancesFromAssemblyComponents);
            options.Add(Properties.Settings.Default.RemoveAppearancesFromFeatures);
            options.Add(Properties.Settings.Default.RemoveAppearancesFromBodies);
            options.Add(Properties.Settings.Default.RemoveAppearancesFromFaces);

            //Scene Settings
            options.Add(Properties.Settings.Default.ChangeScene);
            options.Add(Properties.Settings.Default.SceneFile);

            return GetMd5(CompressOptionInformation(options));
        }

        private static string CompressOptionInformation(List<object> options)
        {
            string optionString = string.Empty;

            foreach (var item in options)
            {
                if (item != null) optionString += item.ToString();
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
