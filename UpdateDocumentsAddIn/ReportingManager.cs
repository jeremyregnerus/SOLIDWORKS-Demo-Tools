using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace UpdateDocumentsAddIn
{
    public static class ReportingManager
    {
        public static string SaveReport(string reportName, List<string> filePaths)
        {
            string report = "There were no files meeting that critera found";

            if (filePaths.Count == 0)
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
