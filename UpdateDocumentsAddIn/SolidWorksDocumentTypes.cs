// <copyright file="SolidWorksDocumentTypes.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System.IO;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swdocumentmgr;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// A set of conversions for different Document Type enumerations within SOLIDWORKS.
    /// </summary>
    public static class SolidWorksDocumentTypes
    {
        /// <summary>
        /// The part file extension.
        /// </summary>
        public const string PARTEXTENSION = ".sldprt";

        /// <summary>
        /// The assembly file extension.
        /// </summary>
        public const string ASSEMBLYEXTENSION = ".sldasm";

        /// <summary>
        /// The drawing file extension.
        /// </summary>
        public const string DRAWINGEXTENSION = ".slddrw";

        /// <summary>
        /// Gets a <see cref="swDocumentTypes_e"/> based on a filepath.
        /// </summary>
        /// <param name="filePath">Filepath to read the file extension from.</param>
        /// <returns>A <see cref="swDocumentTypes_e"/>.</returns>
        public static swDocumentTypes_e GetDocumentType(string filePath)
        {
            switch (Path.GetExtension(filePath).ToLower())
            {
                case PARTEXTENSION:
                    return swDocumentTypes_e.swDocPART;
                case ASSEMBLYEXTENSION:
                    return swDocumentTypes_e.swDocASSEMBLY;
                case DRAWINGEXTENSION:
                    return swDocumentTypes_e.swDocDRAWING;
                default:
                    return swDocumentTypes_e.swDocNONE;
            }
        }

        /// <summary>
        /// Gets a <see cref="swDocumentTypes_e"/> based on a <see cref="SwDmDocumentType"/>.
        /// </summary>
        /// <param name="docType">A <see cref="swDocumentTypes_e"/> to evaluate.</param>
        /// <returns>A <see cref="swDocumentTypes_e"/>.</returns>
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

        /// <summary>
        /// Gets a file extension string based on a <see cref="swDocumentTypes_e"/>.
        /// </summary>
        /// <param name="docType">A <see cref="swDocumentTypes_e"/> to evaluate.</param>
        /// <returns>A file extension string.</returns>
        public static string GetDocumentExtension(swDocumentTypes_e docType)
        {
            switch (docType)
            {
                case swDocumentTypes_e.swDocPART:
                    return PARTEXTENSION;
                case swDocumentTypes_e.swDocASSEMBLY:
                    return ASSEMBLYEXTENSION;
                case swDocumentTypes_e.swDocDRAWING:
                    return DRAWINGEXTENSION;
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// Gets a file extension string based on a <see cref="SwDmDocumentType"/>.
        /// </summary>
        /// <param name="docType">A <see cref="SwDmDocumentType"/> to evaluate.</param>
        /// <returns>A file extension string.</returns>
        public static string GetDocumentExtension(SwDmDocumentType docType)
        {
            switch (docType)
            {
                case SwDmDocumentType.swDmDocumentPart:
                    return PARTEXTENSION;
                case SwDmDocumentType.swDmDocumentAssembly:
                    return ASSEMBLYEXTENSION;
                case SwDmDocumentType.swDmDocumentDrawing:
                    return DRAWINGEXTENSION;
                default:
                    return string.Empty;
            }
        }
    }
}
