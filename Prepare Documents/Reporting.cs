using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Microsoft.Win32;
using System.Windows;
using System.Security.Cryptography;

namespace Prepare_Documents
{
    public static class Reporting
    {

        public static string SaveReport(string reportName, List<string> filePaths)
        {
            string report = "There were no files meeting that critera found";

            if(filePaths.Count == 0)
            {
                MessageBox.Show(report, "No Files Found", MessageBoxButton.OK, MessageBoxImage.Information);
                return report;
            }

            report = string.Format("Report for {0}", reportName);

            foreach (string path in filePaths)
            {
                report = report + Environment.NewLine + path;
            }

            SaveFileDialog dialog = new SaveFileDialog() { Title = reportName, Filter = "Text File (*.txt)|*.txt", FileName = reportName + ".txt" };
            if ((bool)dialog.ShowDialog())
            {
                File.WriteAllText(dialog.FileName, report);
                return string.Format("Finished saving {0}", dialog.FileName);
            }
            else
            {
                return "Save Cancelled";
            }
        }

        public static void GenerateVersionInfo()
        {
            List<object> settings = new List<object>();

            //add the application version info
            Version appVersion = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            settings.Add(appVersion.ToString());

            settings.Add(Properties.Settings.Default.DocumentManagerVersion);

            //get the settings from reference geometry
            settings.Add(Properties.Settings.Default.DisplayOrigins);
            settings.Add(Properties.Settings.Default.ShowOrigins);
            settings.Add(Properties.Settings.Default.DisplayPlanes);
            settings.Add(Properties.Settings.Default.ShowPlanes);
            settings.Add(Properties.Settings.Default.DisplayAxis);
            settings.Add(Properties.Settings.Default.ShowAxis);
            settings.Add(Properties.Settings.Default.DisplayTemporaryAxis);
            settings.Add(Properties.Settings.Default.DisplayCoordinateSystems);
            settings.Add(Properties.Settings.Default.ShowCoordinateSystems);
            settings.Add(Properties.Settings.Default.DisplayReferencePoints);
            settings.Add(Properties.Settings.Default.ShowReferencePoints);
            settings.Add(Properties.Settings.Default.DisplayRoutingPoints);
            settings.Add(Properties.Settings.Default.ShowRoutingPoints);
            //get the settings from model geometry
            settings.Add(Properties.Settings.Default.DisplaySketches);
            settings.Add(Properties.Settings.Default.ShowSketches);
            settings.Add(Properties.Settings.Default.DisplaySketchRelationships);
            settings.Add(Properties.Settings.Default.DisplayCurves);
            settings.Add(Properties.Settings.Default.ShowCurves);
            settings.Add(Properties.Settings.Default.DisplayLiveSectionPlanes);
            //get the settings from Feature Manager
            settings.Add(Properties.Settings.Default.ChangeFeatureManagerWidth);
            settings.Add(Properties.Settings.Default.FeatureManagerWidth);
            settings.Add(Properties.Settings.Default.ShowFeatureNames);
            settings.Add(Properties.Settings.Default.ShowFeatureDescription);
            settings.Add(Properties.Settings.Default.GroupComponentInstances);
            settings.Add(Properties.Settings.Default.ShowComponentNames);
            settings.Add(Properties.Settings.Default.ShowComponentDescriptions);
            settings.Add(Properties.Settings.Default.ShowComponentConfigurationNames);
            settings.Add(Properties.Settings.Default.ShowComponentConfigurationDescriptions);
            settings.Add(Properties.Settings.Default.ShowDisplayStateNames);
            //get the settings from Annotations
            settings.Add(Properties.Settings.Default.AlwaysDisplayTextSameSize);
            settings.Add(Properties.Settings.Default.AnnotationsUseAssemblySettings);
            settings.Add(Properties.Settings.Default.ShowDimensionNames);
            settings.Add(Properties.Settings.Default.ShowFeatureDimensions);
            settings.Add(Properties.Settings.Default.ShowDimXpertDimensions);
            settings.Add(Properties.Settings.Default.DisplayCosmeticThreads);
            settings.Add(Properties.Settings.Default.ShowCosmeticThreads);
            settings.Add(Properties.Settings.Default.ShadedCosmeticThreads);
            settings.Add(Properties.Settings.Default.ChangeDraftingStandard);
            settings.Add(Properties.Settings.Default.DraftingStandardFile);
            //get the settings from appearances
            settings.Add(Properties.Settings.Default.RemoveAppearancesFromDocuments);
            settings.Add(Properties.Settings.Default.RemoveAppearancesFromComponents);
            settings.Add(Properties.Settings.Default.RemoveAppearancesFromFeaures);
            settings.Add(Properties.Settings.Default.RemoveAppearancesFromBodies);
            settings.Add(Properties.Settings.Default.RemoveAppearancesFromFaces);
            //get scene settings
            settings.Add(Properties.Settings.Default.DisplayLights);
            settings.Add(Properties.Settings.Default.DisplayCameras);
            settings.Add(Properties.Settings.Default.ChangeDisplayStyle);
            settings.Add(Properties.Settings.Default.DisplayStyle);
            settings.Add(Properties.Settings.Default.ChangeScene);
            settings.Add(Properties.Settings.Default.SceneLocation);
            //configuration settings
            settings.Add(Properties.Settings.Default.IgnoreConfigurations);
            settings.Add(Properties.Settings.Default.SortConfigurations);
            settings.Add(Properties.Settings.Default.ConfigurationSorting);

            string versionString = string.Empty;

            foreach (var item in settings)
            {
                versionString += item.ToString();
            }

            Properties.Settings.Default.Version = GetMd5(versionString);

            //MessageBox.Show(Properties.Settings.Default.Version, "Version Code", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private static string GetMd5(string info)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = System.Text.Encoding.ASCII.GetBytes(info);
                byte[] hash = md5.ComputeHash(inputBytes);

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
