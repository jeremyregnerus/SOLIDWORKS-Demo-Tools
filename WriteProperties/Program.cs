using SolidWorks.Interop.swdocumentmgr;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace WriteProperties
{
    class Program
    {
        static ISwDMApplication4 docManager;
        static List<string> propertiesToRead = new List<string>() { "Number", "Description", "Revision", "Material", "Finish", "Weight" };
        const string lic = "DSSOLIDWORKS:swdocmgr_general-11785-02051-00064-33793-08504-34307-00007-09968-22652-49825-39292-24451-06690-53884-61442-00819-03241-32119-37790-03110-41092-23936-19728-15693-09521-23825-18749-19757-14337-26722-56410-60638-25690-25184-1087";

        static char[] charactersToQuote = { ',', '"', '\n' };
        const string QUOTE = "\"";
        const string QUOTEFORMATTED = "\"\"";


        static void Main(string[] args)
        {
            string directoryPath = GetDirectory(args);

            if (string.IsNullOrEmpty(directoryPath)) return;

            if (!LoadDocManager()) return;

            string outputPath = Path.Combine(directoryPath, "Output.csv");

            StringBuilder sb = new StringBuilder();
            sb.AppendLine("File Name," + string.Join(",", propertiesToRead));

            int counter = 0;

            foreach (string filePath in Directory.EnumerateFiles(directoryPath, "*.sld*", SearchOption.AllDirectories))
            {
                SwDMDocument21 dmDocument = GetDocument(filePath);
                if (dmDocument == null) continue;

                WriteProperties(sb, dmDocument, filePath);
                counter++;
            }

            File.WriteAllText(outputPath, sb.ToString());

            Console.WriteLine("{0} files read and saved to {1}", counter, outputPath);
            Console.ReadLine();
        }

        static string GetDirectory(string[] args)
        {
            if (args != null && args.Count() > 0 && Directory.Exists(args[0])) return args[0];

            Console.WriteLine("Directory to read:");
            string filePath = Console.ReadLine();

            if (Directory.Exists(filePath)) return filePath;

            Console.WriteLine("Directory does not exists: {0}", filePath);
            return string.Empty;
        }

        static bool LoadDocManager()
        {
            if (docManager != null) return true;

            try
            {
                SwDMClassFactory factory = new SwDMClassFactory();
                if (factory == null) throw new NullReferenceException(nameof(SwDMClassFactory));

                docManager = (SwDMApplication4)factory.GetApplication(lic);
                if (docManager == null) throw new NullReferenceException(nameof(SwDMApplication4));

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Document Manager failed to load: {0}", ex.Message);
                Console.ReadLine();
                return false;
            }
        }

        static SwDMDocument21 GetDocument(string filePath)
        {
            SwDmDocumentType documentType = GetDocType(filePath);
            if (documentType == SwDmDocumentType.swDmDocumentUnknown) return null;

            SwDmDocumentOpenError result = SwDmDocumentOpenError.swDmDocumentOpenErrorNone;
            SwDMDocument21 dmDocument = (SwDMDocument21)docManager.GetDocument(filePath, documentType, true, out result);

            if (result == SwDmDocumentOpenError.swDmDocumentOpenErrorNone || result == SwDmDocumentOpenError.swDmDocumentOpenErrorFileReadOnly) return dmDocument;

            if (dmDocument != null) dmDocument.CloseDoc();

            return null;
        }

        static SwDmDocumentType GetDocType(string filePath)
        {
            if (filePath.Contains("~$")) return SwDmDocumentType.swDmDocumentUnknown;

            switch (Path.GetExtension(filePath).ToLower())
            {
                case ".sldprt": return SwDmDocumentType.swDmDocumentPart;
                case ".sldasm": return SwDmDocumentType.swDmDocumentAssembly;
                case ".slddrw": return SwDmDocumentType.swDmDocumentDrawing;
                default: return SwDmDocumentType.swDmDocumentUnknown;
            }
        }

        static void WriteProperties(StringBuilder sb, SwDMDocument21 dmDocument, string filePath)
        {
            Console.WriteLine("Reading {0}", filePath);

            List<string> propertiesInFile = new List<string>();

            if (dmDocument.GetCustomPropertyCount() > 0) propertiesInFile.AddRange(dmDocument.GetCustomPropertyNames());

            string csvLine = filePath;

            foreach (string property in propertiesToRead)
            {
                string propertyValue = "";

                if (propertiesInFile.Any(s => string.Compare(s, property, true) == 0))
                {
                    SwDmCustomInfoType propertyType = SwDmCustomInfoType.swDmCustomInfoText;

                    string resolvedValue;

                    propertyValue = dmDocument.GetCustomPropertyValues(property, out propertyType, out resolvedValue);
                }

                csvLine = csvLine + "," + FixChars(propertyValue);
            }

            sb.AppendLine(csvLine);
            
            dmDocument.CloseDoc();
        }

        static string FixChars(string s)
        {
            if (s.Contains(QUOTE)) s = s.Replace(QUOTE, QUOTEFORMATTED);

            if (s.IndexOfAny(charactersToQuote) > -1) s = QUOTE + s + QUOTE;

            return s;
        }

    }
}
