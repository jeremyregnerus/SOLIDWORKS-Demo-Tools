using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prepare_Documents.SolidWorksTools
{
    public class SolidWorksDocumentInfo
    {

        public SolidWorksDocumentInfo() { }

        public SolidWorksDocumentInfo(string filePath, string configurationName, int configurationID)
        {
            FilePath = filePath;
            ConfigurationName = configurationName;
            ConfigurationID = configurationID;
        }

        public string FilePath { get; set; }

        public string ConfigurationName { get; set; }

        public int ConfigurationID { get; set; }

    }
}
