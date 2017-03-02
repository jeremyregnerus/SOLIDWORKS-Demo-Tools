using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prepare_Documents.DocumentManager
{
    /// <summary>
    /// External References contains basic information on an External Refernce
    /// </summary>
    public class ExternalReference
    {
        /// <summary>
        /// Filepath of the External Reference
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// Configuration Name of the External Reference
        /// </summary>
        public string Configuration { get; set; }
    }
}
