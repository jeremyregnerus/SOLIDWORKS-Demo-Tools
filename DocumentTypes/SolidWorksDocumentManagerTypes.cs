// <copyright file="SolidWorksDocumentManagerTypes.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System.IO;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swdocumentmgr;

namespace DocumentTypes
{
    /// <summary>
    /// Get Document Manager document types.
    /// </summary>
    public static class SolidWorksDocumentManagerTypes
    {
        /// <summary>
        /// Gets a Document Manager type based on a filepath's extension.
        /// </summary>
        /// <param name="filePath">Filepath to get the extension from.</param>
        /// <returns>A <see cref="SwDmDocumentType"/>.</returns>
        public static SwDmDocumentType GetDocumentType(string filePath)
        {
            switch (Path.GetExtension(filePath).ToLower())
            {
                case SolidWorksExtensions.Part:
                    return SwDmDocumentType.swDmDocumentPart;
                case SolidWorksExtensions.Assembly:
                    return SwDmDocumentType.swDmDocumentAssembly;
                case SolidWorksExtensions.Drawing:
                    return SwDmDocumentType.swDmDocumentDrawing;
                default:
                    return SwDmDocumentType.swDmDocumentUnknown;
            }
        }

        /// <summary>
        /// Gets a Document Manager document type based on a SolidWorks document type.
        /// </summary>
        /// <param name="documentType">A <see cref="SolidWorksDocumentTypes"/>.</param>
        /// <returns>A <see cref="SwDmDocumentType"/>.</returns>
        public static SwDmDocumentType GetDocumentType(swDocumentTypes_e documentType)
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
