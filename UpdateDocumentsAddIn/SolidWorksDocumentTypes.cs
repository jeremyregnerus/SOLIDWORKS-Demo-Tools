using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swdocumentmgr;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UpdateDocumentsAddIn
{
    public static class SolidWorksDocumentTypes
    {
        public const string partExtension = ".sldprt";
        public const string assemblyExtension = ".sldasm";
        public const string drawingExtension = ".slddrw";

        public static swDocumentTypes_e GetDocumentType(string filePath)
        {
            switch (Path.GetExtension(filePath).ToLower())
            {
                case partExtension:
                    return swDocumentTypes_e.swDocPART;
                case assemblyExtension:
                    return swDocumentTypes_e.swDocASSEMBLY;
                case drawingExtension:
                    return swDocumentTypes_e.swDocDRAWING;
                default:
                    return swDocumentTypes_e.swDocNONE;
            }
        }

        public static swDocumentTypes_e GetDocumentType(SwDmDocumentType docType)
        {
            switch (docType)
            {
                case SwDmDocumentType.swDmDocumentPart:
                    return swDocumentTypes_e.swDocPART;
                case SwDmDocumentType.swDmDocumentAssembly:
                    return swDocumentTypes_e.swDocASSEMBLY;
                case SwDmDocumentType.swDmDocumentDrawing:
                    return swDocumentTypes_e.swDocDRAWING;
                default:
                    return swDocumentTypes_e.swDocNONE;
            }
        }

        public static string GetDocumentExtension(swDocumentTypes_e docType)
        {
            switch (docType)
            {
                case swDocumentTypes_e.swDocPART:
                    return partExtension;
                case swDocumentTypes_e.swDocASSEMBLY:
                    return assemblyExtension;
                case swDocumentTypes_e.swDocDRAWING:
                    return drawingExtension;
                default:
                    return string.Empty;
            }
        }

        public static string GetDocumentExtension(SwDmDocumentType docType)
        {
            switch (docType)
            {
                case SwDmDocumentType.swDmDocumentPart:
                    return partExtension;
                case SwDmDocumentType.swDmDocumentAssembly:
                    return assemblyExtension;
                case SwDmDocumentType.swDmDocumentDrawing:
                    return drawingExtension;
                default:
                    return string.Empty;
            }
        }
    }
}
