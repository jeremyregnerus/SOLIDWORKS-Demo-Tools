// <copyright file="Reporting.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using Microsoft.Win32;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Class for reporting results of the update process.
    /// </summary>
    public static class Reporting
    {
        /// <summary>
        /// Saves a copy of the update process as a file.
        /// </summary>
        /// <param name="reportName">Name of the report.</param>
        /// <param name="filePaths">List of locations to save the files.</param>
        /// <returns>Returns a string specifying of the report has been succesfully saved.</returns>
        public static string SaveReport(string reportName, List<string> filePaths)
        {
            string report = "There were no files meeting that critera found";

            if (filePaths == null || filePaths.Count == 0)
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
    }
}
