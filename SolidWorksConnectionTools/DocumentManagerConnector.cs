// <copyright file="DocumentManagerConnector.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.IO;
using JSR.BaseClassLibrary;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swdocumentmgr;

namespace SolidWorksConnectionTools
{
    /// <summary>
    /// Provides connection to the SOLIDWORKS Document Manager API.
    /// </summary>
    public class DocumentManagerConnector : BaseClass, IApplicationConnector
    {
        // This is a SOLIDWORKS 2020 Document Manager License Code.
        private const string DOCMANAGERLICENSE = "DSSOLIDWORKS:swdocmgr_general-11785-02051-00064-17409-08598-34307-00007-33928-49561-13557-53033-28223-18420-57406-16391-05185-00770-43842-20903-05306-22190-23720-19728-15693-09521-23825-18749-19757-14337-24678-54362-56554-25690-25696-965";

        private readonly List<string> searchPaths = new List<string>();

        private SwDMApplication4 dmApp;

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentManagerConnector"/> class.
        /// </summary>
        public DocumentManagerConnector()
        {
            Load();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="DocumentManagerConnector"/> class.
        /// </summary>
        /// <param name="dmApp">A <see cref="SwDMApplication4"/> provided by the Document Manager API.</param>
        public DocumentManagerConnector(SwDMApplication4 dmApp)
        {
            DmApp = dmApp;
        }

        /// <summary>
        /// Gets the Document Manager object.
        /// </summary>
        public SwDMApplication4 DmApp
        {
            get => dmApp;

            private set
            {
                if (SetValue(value, ref dmApp))
                {
                    NotifyPropertiesChanged(new string[] { nameof(IsLoaded), nameof(Version) });
                }
            }
        }

        /// <summary>
        /// Gets a value indicating whether the Document Manager is loaded.
        /// </summary>
        public bool IsLoaded => dmApp != null;

        /// <summary>
        /// Gets the version of SolidWorks files this class suppports.
        /// </summary>
        public int Version => IsLoaded ? dmApp.GetLatestSupportedFileVersion() : 0;

        /// <summary>
        /// Gets a <see cref="SwDmDocumentType"/> <see cref="Enum"/> from a filename.
        /// </summary>
        /// <param name="filePath">Filepath to evaluate.</param>
        /// <returns>A <see cref="SwDmDocumentType"/> for the filename provided.</returns>
        public static SwDmDocumentType GetDocumentType(string filePath)
        {
            switch (Path.GetExtension(filePath).ToLower())
            {
                case SolidWorksConnector.PartExtension:
                    return SwDmDocumentType.swDmDocumentPart;
                case SolidWorksConnector.AssemblyExtension:
                    return SwDmDocumentType.swDmDocumentAssembly;
                case SolidWorksConnector.DrawingExtension:
                    return SwDmDocumentType.swDmDocumentDrawing;
                default:
                    return SwDmDocumentType.swDmDocumentUnknown;
            }
        }

        /// <summary>
        /// Gets a <see cref="SwDmDocumentType"/> <see cref="Enum"/> from a SolidWorks <see cref="swDocumentTypes_e"/> <see cref="Enum"/>.
        /// </summary>
        /// <param name="docType">A SolidWorks <see cref="swDocumentTypes_e"/> <see cref="Enum"/>.</param>
        /// <returns>A <see cref="SwDmDocumentType"/> <see cref="Enum"/> for the provided SolidWorks type.</returns>
        public static SwDmDocumentType GetDocumentType(swDocumentTypes_e docType)
        {
            switch (docType)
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

        /// <summary>
        /// Loads the Document Manager.
        /// </summary>
        /// <returns>True if the Document Manager was loaded, otherwise false.</returns>
        public bool Load()
        {
            if (IsLoaded)
            {
                Message = "Document Manager loaded";
                return true;
            }

            try
            {
                SwDMClassFactory factory = new SwDMClassFactory();
                if (factory == null)
                {
                    throw new NullReferenceException(nameof(SwDMClassFactory));
                }

                DmApp = (SwDMApplication4)factory.GetApplication(DOCMANAGERLICENSE);

                if (dmApp == null)
                {
                    throw new NullReferenceException(nameof(SwDMApplication4));
                }

                Message = "Document Manager loaded";
                return true;
            }
            catch (Exception)
            {
                Message = "Document Manager failed to load";
                return false;
            }
        }

        /// <summary>
        /// Gets a SolidWorks document from a filepath.
        /// </summary>
        /// <param name="fileName">File path of the SolidWorks document to open.</param>
        /// <returns>A <see cref="SwDMDocument23"/> reference to the SolidWorks file.</returns>
        public SwDMDocument23 GetDocument(string fileName)
        {
            return (SwDMDocument23)dmApp.GetDocument(fileName, GetDocumentType(fileName), true, out _);
        }

        /// <summary>
        /// Gets a SolidWorks document from a Component.
        /// </summary>
        /// <param name="dmComponent">Document Manager Component to get the Document object from.</param>
        /// <returns>A <see cref="SwDMDocument23"/> reference to a SolidWorks file.</returns>
        public SwDMDocument23 GetDocumentFromComponent(SwDMComponent10 dmComponent)
        {
            if (dmComponent == null)
            {
                return null;
            }

            if (!dmComponent.IsVirtual)
            {
                return GetDocument(dmComponent.PathName);
            }

            return (SwDMDocument23)dmComponent.GetDocument2(true, GetSearchOption(), out _);
        }

        /// <summary>
        /// Gets a specification for evaluating external references.
        /// </summary>
        /// <param name="configurationName">The Configuration Name to get the External reference options.</param>
        /// <returns>A specification for evaluating external references.</returns>
        public SwDMExternalReferenceOption2 GetExternalReferenceOption(string configurationName)
        {
            SwDMExternalReferenceOption2 dmExtRefOpt = dmApp.GetExternalReferenceOptionObject2();
            dmExtRefOpt.SearchOption = GetSearchOption();
            dmExtRefOpt.NeedSuppress = true;
            dmExtRefOpt.Configuration = configurationName;

            return dmExtRefOpt;
        }

        /// <summary>
        /// Gets search options for the Document Manager.
        /// </summary>
        /// <returns>A Document Manager Search Path option specification.</returns>
        public SwDMSearchOption GetSearchOption()
        {
            SwDMSearchOption dmSearchOption = dmApp.GetSearchOptionObject();

            foreach (string path in searchPaths)
            {
                dmSearchOption.AddSearchPath(path);
            }

            return dmSearchOption;
        }

        /// <summary>
        /// Adds search paths to the list of Document Manager search paths.
        /// </summary>
        /// <param name="paths">A List of paths to add.</param>
        public void AddSearchPaths(IEnumerable<string> paths)
        {
            if (paths != null)
            {
                foreach (string path in paths)
                {
                    if (!searchPaths.Contains(path))
                    {
                        searchPaths.Add(path);
                    }
                }
            }
        }
    }
}
