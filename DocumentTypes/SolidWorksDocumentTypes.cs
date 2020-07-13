// <copyright file="SolidWorksDocumentTypes.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System.IO;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swdocumentmgr;

namespace DocumentTypes
{
    /// <summary>
    /// Get SolidWorks document Types.
    /// </summary>
    public static class SolidWorksDocumentTypes
    {
        /// <summary>
        /// Gets a SolidWorks document type based on a filepath's extension.
        /// </summary>
        /// <param name="filePath">Filepath to to get the extension from.</param>
        /// <returns>A <see cref="swDocumentTypes_e"/>.</returns>
        public static swDocumentTypes_e GetDocumentType(string filePath)
        {
            switch (Path.GetExtension(filePath).ToLower())
            {
                case SolidWorksExtensions.Part:
                    return swDocumentTypes_e.swDocPART;
                case SolidWorksExtensions.Assembly:
                    return swDocumentTypes_e.swDocASSEMBLY;
                case SolidWorksExtensions.Drawing:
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
        public static swDocumentTypes_e GetDocumentType(SwDmDocumentType documentType)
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
    }
}
