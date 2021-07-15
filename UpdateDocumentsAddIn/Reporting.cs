// <copyright file="Reporting.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.IO;
using System.Windows;
using JSR.NumberGenerator;
using Microsoft.Win32;
using UpdateDocuments;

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
        /// <param name="processedDocuments">A Status output from UpdateDocuments.</param>
        public static void GenerateReport(DateTime startTime, DateTime endTime, List<Status> processedDocuments)
        {
            try
            {
                SaveFileDialog dialog = new SaveFileDialog() { Title = "Save Report", Filter = "Text File|*txt", FileName = $"Update Document Report - {SerialNumber.GetFormattedSerialNumber()}.txt", AddExtension = true };

                if ((bool)dialog.ShowDialog())
                {
                    using (TextWriter textWriter = new StreamWriter(dialog.FileName))
                    {
                        textWriter.WriteLine($"Document Updates | Started: {startTime} | Finished: {endTime} | Ellapsed: {endTime.Second - startTime.Second} seconds | Documents Processed: {processedDocuments.Count}");

                        List<Status> status = new List<Status>(processedDocuments.FindAll(x => x.Updated));
                        GenerateReportFiles(textWriter, status, $"*****UPDATED DOCUMENTS ({status.Count})*****");

                        status = new List<Status>(processedDocuments.FindAll(x => x.ErrorsOrWarnings));
                        GenerateReportFiles(textWriter, status, $"*****DOCUMENTS WITH ERRORS OR WARNINGS ({status.Count})*****");

                        status = new List<Status>(processedDocuments.FindAll(x => x.ExternalReferences));
                        GenerateReportFiles(textWriter, status, $"*****DOCUMENTS WITH EXTERNAL REFERENCES ({status.Count})*****");

                        status = new List<Status>(processedDocuments.FindAll(x => x.Helixes));
                        GenerateReportFiles(textWriter, status, $"*****DOCUMENTS WITH HELICAL FEATURES ({status.Count})*****");

                        status = new List<Status>(processedDocuments.FindAll(x => x.MultipleConfigurations));
                        GenerateReportFiles(textWriter, status, $"*****DOCUMENTS WITH MULTIPLE CONFIGURATIONS ({status.Count})*****");

                        status = new List<Status>(processedDocuments.FindAll(x => x.ReadOnly));
                        GenerateReportFiles(textWriter, status, $"*****READ-ONLY DOCUMENTS ({status.Count})*****");

                        status = new List<Status>(processedDocuments.FindAll(x => x.Incompatible));
                        GenerateReportFiles(textWriter, status, $"*****INCOMPATIBLE FILES*****");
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
        /// <param name="processedDocuments">Filepaths to include in output.</param>
        /// <param name="header">The text to proceed the output of filenames.</param>
        private static void GenerateReportFiles(TextWriter textWriter, List<Status> processedDocuments, string header)
        {
            if (processedDocuments.Count > 0)
            {
                textWriter.Write(string.Empty);
                textWriter.Write(string.Empty);
                textWriter.Write(header);

                foreach (Status status in processedDocuments)
                {
                    textWriter.WriteLine(status.FilePath);
                }
            }
        }
    }
}
