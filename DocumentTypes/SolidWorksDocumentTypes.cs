// <copyright file="SolidWorksDocumentTypes.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System.IO;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swdocumentmgr;

namespace DocumentTypes
{
    /// <summary>
    /// Provides conversion of different document types used by SOLIDWORKS, the Document Manager, and Windows File System.
    /// </summary>
    public static class SolidWorksDocumentTypes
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

        /// <summary>
        /// Gets a SolidWorks document type based on a filepath's extension.
        /// </summary>
        /// <param name="filePath">Filepath to to get the extension from.</param>
        /// <returns>A <see cref="swDocumentTypes_e"/>.</returns>
        public static swDocumentTypes_e GetSolidWorksDocumentType(string filePath)
        {
            switch (Path.GetExtension(filePath).ToLower())
            {
                case Part:
                    return swDocumentTypes_e.swDocPART;
                case Assembly:
                    return swDocumentTypes_e.swDocASSEMBLY;
                case Drawing:
                    return swDocumentTypes_e.swDocDRAWING;
                default:
                    return swDocumentTypes_e.swDocNONE;
            }
        }

        /// <summary>
        /// Gets a SolidWorks document type based on a Document Manager document type.
        /// </summary>
        /// <param name="documentType">A <see cref="SwDmDocumentType"/>.</param>
        /// <returns>A <see cref="swDocumentTypes_e"/>.</returns>
        public static swDocumentTypes_e GetSolidWorksDocumentType(SwDmDocumentType documentType)
        {
            switch (documentType)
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
        /// Gets a Document Manager type based on a filepath's extension.
        /// </summary>
        /// <param name="filePath">Filepath to get the extension from.</param>
        /// <returns>A <see cref="SwDmDocumentType"/>.</returns>
        public static SwDmDocumentType GetDocumentManagerDocumentType(string filePath)
        {
            switch (Path.GetExtension(filePath).ToLower())
            {
                case Part:
                    return SwDmDocumentType.swDmDocumentPart;
                case Assembly:
                    return SwDmDocumentType.swDmDocumentAssembly;
                case Drawing:
                    return SwDmDocumentType.swDmDocumentDrawing;
                default:
                    return SwDmDocumentType.swDmDocumentUnknown;
            }
        }

        /// <summary>
        /// Gets a Document Manager document type based on a SolidWorks document type.
        /// </summary>
        /// <param name="documentType">A <see cref="global::DocumentTypes"/>.</param>
        /// <returns>A <see cref="SwDmDocumentType"/>.</returns>
        public static SwDmDocumentType GetDocumentManagerDocumentType(swDocumentTypes_e documentType)
        {
            switch (documentType)
            {
                case swDocumentTypes_e.swDocPART:
                    return SwDmDocumentType.swDmDocumentPart;
                case swDocumentTypes_e.swDocASSEMBLY:
                    return SwDmDocumentType.swDmDocumentAssembly;
                case swDocumentTypes_e.swDocDRAWING:
                    return SwDmDocumentType.swDmDocumentDrawing;
                default:
                    return SwDmDocumentType.swDmDocumentUnknown;
            }
        }
    }
}
