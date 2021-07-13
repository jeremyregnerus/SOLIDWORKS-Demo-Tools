using SolidWorks.Interop.swdocumentmgr;
using SolidWorksConnectionTools;
using System;
using System.Collections.Generic;
using System.IO;

namespace Rename_SOLIDWORKS_Files
{
    public class RenameFiles
    {
        private readonly DocumentManagerConnector documentManagerConnector = new DocumentManagerConnector();
        private readonly SolidWorksConnector solidWorksConnector = new SolidWorksConnector();

        public RenameFiles()
        {
            if (!documentManagerConnector.IsLoaded)
            {
                throw new ApplicationException("Could not launch the Document Connector.");
            }
            else if (!solidWorksConnector.IsLoaded)
            {
                throw new ApplicationException("Could not launch the SolidWorks Connector");
            }
        }

        public bool renameDirectory(string path)
        {
            documentManagerConnector.AddSearchPaths(new List<string>() { path });

            foreach (string fileName in Directory.GetFiles(path))
            {

            }

            throw new NotImplementedException();
        }

        private string GetNewFilePath(string filePath)
        {
            throw new NotImplementedException();
        }

        private string GetNewFilePath(SwDMDocument27 document)
        {
            throw new NotImplementedException();
        }

        private string GetNewName(string fileName)
        {
            try
            {
                if (!File.Exists(fileName))
                {
                    throw new ArgumentException($"The file {fileName} does not exist.");
                }

                return GetNewFileName(documentManagerConnector.GetDocument(fileName));
            }
            catch (Exception)
            {
                return string.Empty;
            }
        }

        private string GetNewFileName(SwDMDocument27 document)
        {
            return $"UBW-{document.GetCustomProperty2("Number", out SwDmCustomInfoType _)}";
        }
    }
}
