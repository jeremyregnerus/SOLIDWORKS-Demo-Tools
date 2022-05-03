// <copyright file="DocumentManagerConnector.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.IO;
using JSR.BaseClassLibrary;
using SolidWorks.Interop.swdocumentmgr;

namespace SolidWorksConnectionTools
{
    /// <summary>
    /// Provides connection to the SOLIDWORKS Document Manager API.
    /// </summary>
    public class DocumentManagerConnector : BaseClass, IApplicationConnector
    {
        // This is a SOLIDWORKS 2021 Document Manager License Code.
        private const string DOCMANAGERLICENSE = "LVX_Internal:swdocmgr_general-11785-02051-00064-50177-06612-36864-49921-00003-60632-24252-14093-65457-25144-54418-46791-07170-16693-24544-32690-55421-62205-45958-12057-44184-48816-56466-51944-56548-55490-07168-14384-27181-27765-12845-12848-491,swdocmgr_previews-11785-02051-00064-50177-06612-36864-49921-00003-62228-60033-57598-52373-50508-59632-44734-51200-54894-20407-27951-03457-59914-45290-12139-44184-48816-56466-51944-56548-55490-07168-14384-27181-27765-12845-12848-492,swdocmgr_geometry-11785-02051-00064-50177-06612-36864-49921-00003-26220-53754-53642-45919-21159-62755-36115-19459-43091-64638-29916-54846-21546-45328-11499-44184-48816-56466-51944-56548-55490-07168-14384-27181-27765-12845-12848-496,swdocmgr_dimxpert-11785-02051-00064-50177-06612-36864-49921-00003-04992-42965-06375-44163-37596-17282-00193-56321-03584-07975-52174-31402-08156-28913-12085-44184-48816-56466-51944-56548-55490-07168-14384-27181-27765-12845-12848-498,swdocmgr_tessellation-11785-02051-00064-50177-06612-36864-49921-00003-04984-03642-05555-07575-44730-27746-22863-35843-37971-23820-57422-39937-60893-18446-12022-44184-48816-56466-51944-56548-55490-07168-14384-27181-27765-12845-12848-494,swdocmgr_xml-11785-02051-00064-50177-06612-36864-49921-00003-58088-38180-45037-20086-19805-25225-28233-58371-10658-42289-16989-27558-58910-53415-11951-44184-48816-56466-51944-56548-55490-07168-14384-27181-27765-12845-12848-491";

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
        public bool IsLoaded { get => dmApp != null; }

        /// <summary>
        /// Gets a list of the search paths being used by this document manager connector.
        /// </summary>
        public List<string> SearchPaths { get; } = new List<string>();

        /// <summary>
        /// Gets the version of SolidWorks files this class suppports.
        /// </summary>
        public int Version { get => IsLoaded ? dmApp.GetLatestSupportedFileVersion() : 0; }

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
                    throw new AppDomainUnloadedException(nameof(SwDMApplication4));
                }

                DmApp = (SwDMApplication4)factory.GetApplication(DOCMANAGERLICENSE);

                if (dmApp == null)
                {
                    throw new AppDomainUnloadedException(nameof(SwDMApplication4));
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
        /// Gets a list of all the components in a SolidWorks document.
        /// </summary>
        /// <param name="filePath">Filepath to a SolidWorks document.</param>
        /// <param name="isBroken">A matching list specifying if the external reference is broken.</param>
        /// <param name="isVirtual">A matching list specifying if the external reference is virtual.</param>
        /// <returns>A list of external component references.</returns>
        public List<string> GetAssemblyReferences(string filePath, out List<bool> isBroken, out List<bool> isVirtual)
        {
            return GetAssemblyReferences(GetDocument(filePath), out isBroken, out isVirtual);
        }

        /// <summary>
        /// Gets a list of all the components in a document.
        /// </summary>
        /// <param name="document">Document Manager Component.</param>
        /// <param name="isBroken">A matching list specifying if the external reference is broken.</param>
        /// <param name="isVirtual">A matching list specifying if the external reference is virtual.</param>
        /// <returns>A list of external component references.</returns>
        public List<string> GetAssemblyReferences(SwDMDocument27 document, out List<bool> isBroken, out List<bool> isVirtual)
        {
            SwDMSearchOption searchOption = GetSearchOption();
            searchOption.SearchFilters = (int)SwDmSearchFilters.SwDmSearchExternalReference + (int)SwDmSearchFilters.SwDmSearchSubfolders;

            return GetExternalReferences(document, searchOption, out isBroken, out isVirtual);
        }

        /// <summary>
        /// Gets a list of all the components within a component.
        /// </summary>
        /// <param name="component">Document Manager Component.</param>
        /// <param name="isBroken">A matching list specifying if the external reference is broken.</param>
        /// <param name="isVirtual">A matching list specifying if the external reference is virtual.</param>
        /// <returns>A list of external component references.</returns>
        public List<string> GetAssemblyReferences(SwDMComponent11 component, out List<bool> isBroken, out List<bool> isVirtual)
        {
            return GetAssemblyReferences(GetDocument(component), out isBroken, out isVirtual);
        }

        /// <summary>
        /// Gets a list of the feature references from a SolidWorsk file.
        /// </summary>
        /// <param name="filePath">Filepath of a SolidWorks document.</param>
        /// <param name="isBroken">A matching list specifying if the external reference is broken.</param>
        /// <param name="isVirtual">A matching list specifying if the external reference is virtual.</param>
        /// <returns>A list of external feature references.</returns>
        public List<string> GetFeatureReferences(string filePath, out List<bool> isBroken, out List<bool> isVirtual)
        {
            return GetFeatureReferences(GetDocument(filePath), out isBroken, out isVirtual);
        }

        /// <summary>
        /// Gets a list of the feature references in a Component.
        /// </summary>
        /// <param name="document">Document Manager Component.</param>
        /// <param name="isBroken">A matching list specifying if the external reference is broken.</param>
        /// <param name="isVirtual">A matching list specifying if the external reference is virtual.</param>
        /// <returns>A list of external feature references.</returns>
        public List<string> GetFeatureReferences(SwDMDocument27 document, out List<bool> isBroken, out List<bool> isVirtual)
        {
            SwDMSearchOption searchOption = GetSearchOption();
            searchOption.SearchFilters = (int)SwDmSearchFilters.SwDmSearchInContextReference + (int)SwDmSearchFilters.SwDmSearchSubfolders;

            return GetExternalReferences(document, searchOption, out isBroken, out isVirtual);
        }

        /// <summary>
        /// Gets a list of the feature references in a Component.
        /// </summary>
        /// <param name="component">Document Manager Component.</param>
        /// <param name="isBroken">A matching list specifying if the external reference is broken.</param>
        /// <param name="isVirtual">A matching list specifying if the external reference is virtual.</param>
        /// <returns>A list of external feature references.</returns>
        public List<string> GetFeatureReferences(SwDMComponent11 component, out List<bool> isBroken, out List<bool> isVirtual)
        {
            return GetFeatureReferences(GetDocument(component), out isBroken, out isVirtual);
        }

        /// <summary>
        /// Get the external references from a SolidWorks document.
        /// </summary>
        /// <param name="filePath">Filepath of the SolidWorks document.</param>
        /// <param name="searchOption">Search options.</param>
        /// <param name="isBroken">A matching list specifying if the external reference is broken.</param>
        /// <param name="isVirtual">A matching list specifying if the external reference is virtual.</param>
        /// <returns>A list of external references.</returns>
        public List<string> GetExternalReferences(string filePath, SwDMSearchOption searchOption, out List<bool> isBroken, out List<bool> isVirtual)
        {
            return GetExternalReferences(GetDocument(filePath), searchOption, out isBroken, out isVirtual);
        }

        /// <summary>
        /// Get the external references from a SolidWorks document.
        /// </summary>
        /// <param name="document">Document Manager Document.</param>
        /// <param name="searchOption">Search options.</param>
        /// <param name="isBroken">A matching list specifying if the external reference is broken.</param>
        /// <param name="isVirtual">A matching list specifying if the external reference is virtual.</param>
        /// <returns>A list of external references.</returns>
#pragma warning disable CA1822 // Mark members as static
        public List<string> GetExternalReferences(SwDMDocument27 document, SwDMSearchOption searchOption, out List<bool> isBroken, out List<bool> isVirtual)
#pragma warning restore CA1822 // Mark members as static
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }

            List<string> references = new List<string>();
            isBroken = new List<bool>();
            isVirtual = new List<bool>();

            string[] documentReferences = document.GetAllExternalReferences5(searchOption, out object brokenReferences, out object virtualReferences, out _, out _);

            if (documentReferences != null && documentReferences.Length > 0)
            {
                for (int i = 0; i < documentReferences.Length - 1; i++)
                {
                    references.Add(references[i]);
                    isBroken.Add(((SwDmReferenceStatus[])brokenReferences)[i] == SwDmReferenceStatus.swDmReferenceStatusBroken);
                    isVirtual.Add(((bool[])virtualReferences)[i]);
                }
            }

            return references;
        }

        /// <summary>
        /// Get the external references from a SolidWorks component.
        /// </summary>
        /// <param name="component">Document Manager Component.</param>
        /// <param name="searchOption">Search options.</param>
        /// <param name="isBroken">A matching list specifying if the external reference is broken.</param>
        /// <param name="isVirtual">A matching list specifying if the external reference is virtual.</param>
        /// <returns>A list of external references.</returns>
        public List<string> GetExternalReferences(SwDMComponent11 component, SwDMSearchOption searchOption, out List<bool> isBroken, out List<bool> isVirtual)
        {
            return GetExternalReferences(GetDocument(component), searchOption, out isBroken, out isVirtual);
        }

        /// <summary>
        /// Gets a SolidWorks document from a filepath.
        /// </summary>
        /// <param name="filePath">File path of the SolidWorks document to open.</param>
        /// <returns>A <see cref="SwDMDocument27"/> reference to the SolidWorks file.</returns>
        public SwDMDocument27 GetDocument(string filePath)
        {
            return (SwDMDocument27)dmApp.GetDocument(filePath, DocumentTypes.SolidWorksDocumentTypes.GetDocumentManagerDocumentType(filePath), true, out _);
        }

        /// <summary>
        /// Gets a SolidWorks document from a Component.
        /// </summary>
        /// <param name="component">Document Manager Component to get the Document object from.</param>
        /// <returns>A <see cref="SwDMDocument27"/> reference to a SolidWorks file.</returns>
        public SwDMDocument27 GetDocument(SwDMComponent11 component)
        {
            if (component == null)
            {
                return null;
            }

            SwDMDocument27 document = (SwDMDocument27)component.GetDocument2(true, GetSearchOption(), out _);

            if (document != null)
            {
                return document;
            }

            if (!File.Exists(component.PathName))
            {
                return null;
            }

            return GetDocument(component.PathName);
        }

        /// <summary>
        /// Gets a specification for evaluating external references.
        /// </summary>
        /// <param name="configurationName">The Configuration Name to get the External reference options.</param>
        /// <returns>A specification for evaluating external references.</returns>
        public SwDMExternalReferenceOption2 GetExternalReferenceOption(string configurationName)
        {
            SwDMExternalReferenceOption2 externalReferenceOption = dmApp.GetExternalReferenceOptionObject2();
            externalReferenceOption.SearchOption = GetSearchOption();
            externalReferenceOption.NeedSuppress = true;
            externalReferenceOption.Configuration = configurationName;

            return externalReferenceOption;
        }

        /// <summary>
        /// Gets search options for the Document Manager.
        /// </summary>
        /// <returns>A Document Manager Search Path option specification.</returns>
        public SwDMSearchOption GetSearchOption()
        {
            SwDMSearchOption searchOption = dmApp.GetSearchOptionObject();
            searchOption.SearchFilters += (int)SwDmSearchFilters.SwDmSearchSubfolders;

            foreach (string path in SearchPaths)
            {
                searchOption.AddSearchPath(path);
            }

            return searchOption;
        }

        /// <summary>
        /// Gets search options for the Document Manager.
        /// </summary>
        /// <param name="searchPaths">A List of search paths.</param>
        /// <returns>A Document Manager Search Path option specification.</returns>
        public SwDMSearchOption GetSearchOption(IEnumerable<string> searchPaths)
        {
            AddSearchPaths(searchPaths);
            return GetSearchOption();
        }

        /// <summary>
        /// Adds search paths to the list of Document Manager search paths.
        /// </summary>
        /// <param name="path">Filepath to add to the list of search paths.</param>
        public void AddSearchPath(string path)
        {
            if (!Directory.Exists(path) && !SearchPaths.Contains(path))
            {
                SearchPaths.Add(path);
            }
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
                    if (!SearchPaths.Contains(path))
                    {
                        SearchPaths.Add(path);
                    }
                }
            }
        }
    }
}
