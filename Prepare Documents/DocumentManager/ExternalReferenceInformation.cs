using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prepare_Documents.DocumentManager
{
    /// <summary>
    /// External References Information contains detailed information regarding External References
    /// </summary>
    public class ExternalReferenceInformation : ExternalReference
    {
        /// <summary>
        /// True if the Component is Suppressed
        /// </summary>
        public bool IsSuppressed { get; set; }

        /// <summary>
        /// True if the Component is Virtual
        /// </summary>
        public bool IsVirtual { get; set; }
    }
}
