using SolidWorks.Interop.swdocumentmgr;
using SolidWorksConnectionTools;
using System.Collections.Generic;
using System.IO;

namespace Rename_SOLIDWORKS_Files
{
    public class FileRename
    {
        public FileRename(DocumentManagerConnector dmConnector, string filePath)
        {
            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"The file {filePath} does not exist.");
            }

            OriginalPathName = filePath;
            OriginalFileName = Path.GetFileNameWithoutExtension(filePath);

            SwDMDocument27 document = dmConnector.GetDocument(filePath);

            NewFileName = $"UBW-{document.GetCustomProperty2("Number", out SwDmCustomInfoType _)}";
            NewPathName = OriginalPathName.Replace(OriginalFileName, NewFileName);
        }

        public string OriginalFileName { get; private set; }

        public string OriginalPathName { get; private set; }

        public string NewFileName { get; private set; }

        public string NewPathName { get; private set; }

        public List<string> references { get; private set; }
    }
}
