// <copyright file="SolidWorksExtensions.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swdocumentmgr;

namespace DocumentTypes
{
    /// <summary>
    /// Contains the SolidWorks Document file extensions.
    /// </summary>
    public static class SolidWorksExtensions
    {
        /// <summary>
        /// The SolidWorks Part document file extension.
        /// </summary>
        public const string Part = ".sldprt";

        /// <summary>
        /// The SolidWorks Assembly document file extension.
        /// </summary>
        public const string Assembly = ".sldasm";

        /// <summary>
        /// The SolidWorks Drawing document file extension.
        /// </summary>
        public const string Drawing = ".slddrw";

        /// <summary>
        /// Gets a file extension based on a SolidWorks document type.
        /// </summary>
        /// <param name="documentType">A <see cref="swDocumentTypes_e"/>.</param>
        /// <returns>A file extension.</returns>
        public static string GetExtension(swDocumentTypes_e documentType)
        {
            switch (documentType)
            {
                case swDocumentTypes_e.swDocPART:
                    return Part;
                case swDocumentTypes_e.swDocASSEMBLY:
                    return Assembly;
                case swDocumentTypes_e.swDocDRAWING:
                    return Drawing;
                default:
                    return string.Empty;
            }
        }

        /// <summary>
        /// Gets a file extension based on a Document Mananger document type.
        /// </summary>
        /// <param name="documentType">A <see cref="SwDmDocumentType"/>.</param>
        /// <returns>A file extension.</returns>
        public static string GetExtension(SwDmDocumentType documentType)
        {
            switch (documentType)
            {
                case SwDmDocumentType.swDmDocumentPart:
                    return Part;
                case SwDmDocumentType.swDmDocumentAssembly:
                    return Assembly;
                case SwDmDocumentType.swDmDocumentDrawing:
                    return Drawing;
                default:
                    return string.Empty;
            }
        }
    }
}
