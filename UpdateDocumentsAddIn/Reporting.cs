// <copyright file="Reporting.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using JSR.NumberGenerator;
using Microsoft.Win32;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Class for reporting on actions within the addin.
    /// </summary>
    public static class Reporting
    {
        /// <summary>
        /// Generates an output file with information regarding the update process.
        /// </summary>
        /// <param name="startTime">Time the process started.</param>
        /// <param name="endTime">Time the process ended.</param>
        /// <param name="errorDocuments">List of documents with errors.</param>
        /// <param name="helixDocuments">List of documents containing helical data.</param>
        /// <param name="externalReferenceDocuments">List of documents with external refernces.</param>
        /// <param name="multipleConfigDocuments">List of documents with multiple configurations.</param>
        /// <param name="processedDocuments">List of documents that have been processed.</param>
        public static void GenerateReport(DateTime startTime, DateTime endTime, List<string> errorDocuments, List<string> helixDocuments, List<string> externalReferenceDocuments, List<string> multipleConfigDocuments, List<string> processedDocuments)
        {
            try
            {
                SaveFileDialog dialog = new SaveFileDialog() { Title = "Save Report", Filter = "Text File|*txt", FileName = $"Update Document Report - {SerialNumber.GetFormattedSerialNumber()}.txt", AddExtension = true };

                if ((bool)dialog.ShowDialog())
                {
                    using (TextWriter textWriter = new StreamWriter(dialog.FileName))
                    {
                        textWriter.WriteLine($"Document Updates | Started: {startTime} | Finished: {endTime} | Ellapsed: {endTime.Second - startTime.Second} seconds | Documents Processed: {processedDocuments.Count}");

                        GenerateReportFiles(textWriter, errorDocuments, "*****The following documents contain warnings or errors and should be evaluated further.*****");
                        GenerateReportFiles(textWriter, helixDocuments, "*****The following documents contain helical data and should be evaluated further.*****");
                        GenerateReportFiles(textWriter, externalReferenceDocuments, "*****The following documents contain external references and should be evaluated further.*****");
                        GenerateReportFiles(textWriter, multipleConfigDocuments, "*****The following documents contain multiple configurations and should be evaluated further.*****");
                        GenerateReportFiles(textWriter, processedDocuments, "The following documents were updated.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Failed to generate report", MessageBoxButton.OK);
            }
        }

        /// <summary>
        /// Outputs lines of filenames to the report.
        /// </summary>
        /// <param name="textWriter">TextWriter to output the text.</param>
        /// <param name="filePaths">Filepaths to include in output.</param>
        /// <param name="header">The text to proceed the output of filenames.</param>
        private static void GenerateReportFiles(TextWriter textWriter, List<string> filePaths, string header)
        {
            if (filePaths.Count > 0)
            {
                textWriter.Write(string.Empty);
                textWriter.Write(string.Empty);
                textWriter.Write(header);

                foreach (string filePath in filePaths)
                {
                    textWriter.WriteLine(filePath);
                }
            }
        }
    }
}
