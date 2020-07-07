// <copyright file="SettingsControls.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using Microsoft.Win32;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Controls the settings of Update Documents.
    /// </summary>
    public static class SettingsControls
    {
        /// <summary>
        /// Resets the settings to their default state.
        /// </summary>
        public static void ResetSettings()
        {
            try
            {
                if (MessageBox.Show("Are you sure you want to reset the default settings?", "Reset Default Settings", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    Properties.Settings.Default.Reset();
                    Properties.Settings.Default.Save();
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Failed to restore default settings", "Reset Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// Generates an MD5 hash based on setting unique to each document.
        /// </summary>
        /// <param name="solidWorksVersion">SolidWorks application version.</param>
        /// <returns>MD5 Hash representing the document specific settings.</returns>
        public static string GetUpdateKey(int solidWorksVersion)
        {
            List<object> options = new List<object>
            {
                solidWorksVersion,
                Assembly.GetExecutingAssembly().GetName().Version,

                // Reference Geometry Settings
                Properties.Settings.Default.DisplayOrigins,
                Properties.Settings.Default.DisplayPlanes,
                Properties.Settings.Default.DisplayAxis,
                Properties.Settings.Default.DisplayTemporaryAxis,
                Properties.Settings.Default.DisplayCoordinateSystems,
                Properties.Settings.Default.DisplayReferencePoints,
                Properties.Settings.Default.DisplayRoutingPoints,

                // Model Geometry Settings
                Properties.Settings.Default.DisplaySketches,
                Properties.Settings.Default.DisplaySketchRelations,
                Properties.Settings.Default.DisplayCurves,
                Properties.Settings.Default.DisplayLiveSectionPlanes,

                // Feature Manager Settings
                Properties.Settings.Default.ChangeFeatureManagerWidth,
                Properties.Settings.Default.FeatureManagerWidth,
                Properties.Settings.Default.ShowFeatureNames,
                Properties.Settings.Default.ShowFeatureDescriptions,
                Properties.Settings.Default.GroupComponentsInAssemblyTree,
                Properties.Settings.Default.ShowComponentNames,
                Properties.Settings.Default.ShowComponentDescriptions,
                Properties.Settings.Default.ShowComponentConfigurationNames,
                Properties.Settings.Default.ShowComponentConfigurationDescriptions,
                Properties.Settings.Default.ShowDisplayStateNames,
                Properties.Settings.Default.ShowFlatTreeView,

                // Annotation Settings
                Properties.Settings.Default.DisplayAnnotations,
                Properties.Settings.Default.AlwaysDisplayTextSameSize,
                Properties.Settings.Default.AnnotationsUseAssemblySettings,
                Properties.Settings.Default.ShowDimensionNames,
                Properties.Settings.Default.ShowFeatureDimensions,
                Properties.Settings.Default.ShowDimXpertDimensions,
                Properties.Settings.Default.DisplayCosmeticThreads,
                Properties.Settings.Default.ShowCosmeticThreads,
                Properties.Settings.Default.DisplayShadedCosmeticThreads,
                Properties.Settings.Default.ChangeDraftingStandard,
                Properties.Settings.Default.DraftingStandardFile,

                // Scene Settings
                Properties.Settings.Default.DisplayLights,
                Properties.Settings.Default.DisplayCameras,
                Properties.Settings.Default.ChangeDisplayStyle,
                Properties.Settings.Default.DisplayStyle,
                Properties.Settings.Default.PerspectiveView,

                // Copnfiguration Settings
                Properties.Settings.Default.ChangeConfigurationSorting,
                Properties.Settings.Default.ConfigurationSorting,

                // Reference Geometry Settings
                Properties.Settings.Default.ShowOrigins,
                Properties.Settings.Default.ShowPlanes,
                Properties.Settings.Default.ShowAxis,
                Properties.Settings.Default.ShowCoordinateSystems,
                Properties.Settings.Default.ShowReferencePoints,
                Properties.Settings.Default.ShowRoutingPoints,

                // Model Geometry Settings
                Properties.Settings.Default.ShowSketches,
                Properties.Settings.Default.ShowCurves,

                // Appearance Settings
                Properties.Settings.Default.RemoveAppearancesFromDocument,
                Properties.Settings.Default.RemoveAppearancesFromAssemblyComponents,
                Properties.Settings.Default.RemoveAppearancesFromFeatures,
                Properties.Settings.Default.RemoveAppearancesFromBodies,
                Properties.Settings.Default.RemoveAppearancesFromFaces,

                // Scene Settings
                Properties.Settings.Default.ChangeScene,
                Properties.Settings.Default.SceneFile,
            };

            return GetMd5(CompressOptionInformation(options));
        }

        /*        public static string GetDocumentUpdateKey(int solidWorksVersion)
                {
                    List<object> options = new List<object>
                    {
                        solidWorksVersion,
                        Assembly.GetExecutingAssembly().GetName().Version,

                        // Reference Geometry Settings
                        Properties.Settings.Default.DisplayOrigins,
                        Properties.Settings.Default.DisplayPlanes,
                        Properties.Settings.Default.DisplayAxis,
                        Properties.Settings.Default.DisplayTemporaryAxis,
                        Properties.Settings.Default.DisplayCoordinateSystems,
                        Properties.Settings.Default.DisplayReferencePoints,
                        Properties.Settings.Default.DisplayRoutingPoints,

                        // Model Geometry Settings
                        Properties.Settings.Default.DisplaySketches,
                        Properties.Settings.Default.DisplaySketchRelations,
                        Properties.Settings.Default.DisplayCurves,
                        Properties.Settings.Default.DisplayLiveSectionPlanes,

                        // Feature Manager Settings
                        Properties.Settings.Default.ChangeFeatureManagerWidth,
                        Properties.Settings.Default.FeatureManagerWidth,
                        Properties.Settings.Default.ShowFeatureNames,
                        Properties.Settings.Default.ShowFeatureDescriptions,
                        Properties.Settings.Default.GroupComponentsInAssemblyTree,
                        Properties.Settings.Default.ShowComponentNames,
                        Properties.Settings.Default.ShowComponentDescriptions,
                        Properties.Settings.Default.ShowComponentConfigurationNames,
                        Properties.Settings.Default.ShowComponentConfigurationDescriptions,
                        Properties.Settings.Default.ShowDisplayStateNames,
                        Properties.Settings.Default.ShowFlatTreeView,

                        // Annotation Settings
                        Properties.Settings.Default.DisplayAnnotations,
                        Properties.Settings.Default.AlwaysDisplayTextSameSize,
                        Properties.Settings.Default.AnnotationsUseAssemblySettings,
                        Properties.Settings.Default.ShowDimensionNames,
                        Properties.Settings.Default.ShowFeatureDimensions,
                        Properties.Settings.Default.ShowDimXpertDimensions,
                        Properties.Settings.Default.DisplayCosmeticThreads,
                        Properties.Settings.Default.ShowCosmeticThreads,
                        Properties.Settings.Default.DisplayShadedCosmeticThreads,
                        Properties.Settings.Default.ChangeDraftingStandard,
                        Properties.Settings.Default.DraftingStandardFile,
                    };

                    return GetMd5(CompressOptionInformation(options));
                }

                public static string GetConfigurationVersionKey(int solidWorksVersion)
                {
                    List<object> options = new List<object>
                    {
                        solidWorksVersion,
                        Assembly.GetExecutingAssembly().GetName().Version,

                        // Scene Settings
                        Properties.Settings.Default.DisplayLights,
                        Properties.Settings.Default.DisplayCameras,
                        Properties.Settings.Default.ChangeDisplayStyle,
                        Properties.Settings.Default.DisplayStyle,
                        Properties.Settings.Default.PerspectiveView,

                        // Copnfiguration Settings
                        Properties.Settings.Default.ChangeConfigurationSorting,
                        Properties.Settings.Default.ConfigurationSorting,

                        // Reference Geometry Settings
                        Properties.Settings.Default.ShowOrigins,
                        Properties.Settings.Default.ShowPlanes,
                        Properties.Settings.Default.ShowAxis,
                        Properties.Settings.Default.ShowCoordinateSystems,
                        Properties.Settings.Default.ShowReferencePoints,
                        Properties.Settings.Default.ShowRoutingPoints,

                        // Model Geometry Settings
                        Properties.Settings.Default.ShowSketches,
                        Properties.Settings.Default.ShowCurves,

                        // Appearance Settings
                        Properties.Settings.Default.RemoveAppearancesFromDocument,
                        Properties.Settings.Default.RemoveAppearancesFromAssemblyComponents,
                        Properties.Settings.Default.RemoveAppearancesFromFeatures,
                        Properties.Settings.Default.RemoveAppearancesFromBodies,
                        Properties.Settings.Default.RemoveAppearancesFromFaces,

                        // Scene Settings
                        Properties.Settings.Default.ChangeScene,
                        Properties.Settings.Default.SceneFile,
                    };

                    return GetMd5(CompressOptionInformation(options));
                }*/

        private static string CompressOptionInformation(List<object> options)
        {
            string optionString = string.Empty;

            foreach (var item in options)
            {
                if (item != null)
                {
                    optionString += item.ToString();
                }
            }

            return optionString;
        }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Security", "CA5351:Do Not Use Broken Cryptographic Algorithms", Justification = "Not used for encryption.")]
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
