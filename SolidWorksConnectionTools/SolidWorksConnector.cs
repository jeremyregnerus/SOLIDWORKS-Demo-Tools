// <copyright file="SolidWorksConnector.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using JSR.BaseClassLibrary;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swdocumentmgr;

namespace SolidWorksConnectionTools
{
    /// <summary>
    /// Provides connection to the SolidWorks application API.
    /// </summary>
    public class SolidWorksConnector : BaseClass, IApplicationConnector
    {
        /// <summary>
        /// File extension used by SolidWorks Part Documents.
        /// </summary>
        public const string PartExtension = ".sldprt";

        /// <summary>
        /// File extension used by SolidWorks Assembly Documents.
        /// </summary>
        public const string AssemblyExtension = ".sldasm";

        /// <summary>
        /// File extension used by SolidWorks Drawing Documents.
        /// </summary>
        public const string DrawingExtension = ".slddrw";

        private const string SOLIDWORKSCONNECTION = "SldWorks.Application";

        private SldWorks swApp;

        /// <summary>
        /// Initializes a new instance of the <see cref="SolidWorksConnector"/> class.
        /// </summary>
        public SolidWorksConnector()
        {
            Load();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SolidWorksConnector"/> class.
        /// </summary>
        /// <param name="swApp">A running instance of the SolidWorks application.</param>
        public SolidWorksConnector(SldWorks swApp)
        {
            SwApp = swApp;
        }

        /// <summary>
        /// Gets the SolidWorks application associated with this class.
        /// </summary>
        public SldWorks SwApp
        {
            get => swApp;
            private set
            {
                if (SetValue(value, ref swApp))
                {
                    NotifyPropertiesChanged(new string[] { nameof(IsLoaded), nameof(Version) });
                }
            }
        }

        /// <summary>
        /// Gets a value indicating whether the SolidWorks application is loaded.
        /// </summary>
        public bool IsLoaded => swApp != null;

        /// <summary>
        /// Gets the version of SolidWorks files this class supports.
        /// </summary>
        public int Version => IsLoaded ? swApp.GetLatestSupportedFileVersion() : 0;

        /// <summary>
        /// Returns a <see cref="swDocumentTypes_e"/> <see cref="Enum"/> for the pathname provided.
        /// </summary>
        /// <param name="filePath">Filepath to evaluate.</param>
        /// <returns>A <see cref="swDocumentTypes_e"/> of the document type provided.</returns>
        public static swDocumentTypes_e GetDocumentType(string filePath)
        {
            switch (Path.GetExtension(filePath).ToLower(CultureInfo.CurrentCulture))
            {
                case PartExtension:
                    return swDocumentTypes_e.swDocPART;
                case AssemblyExtension:
                    return swDocumentTypes_e.swDocASSEMBLY;
                case DrawingExtension:
                    return swDocumentTypes_e.swDocDRAWING;
                default:
                    return swDocumentTypes_e.swDocNONE;
            }
        }

        /// <summary>
        /// Returns a <see cref="swDocumentTypes_e"/> <see cref="Enum"/> for the Document Manager enum provided.
        /// </summary>
        /// <param name="docType">Document Manager enum representing a document type.</param>
        /// <returns>A <see cref="swDocumentTypes_e"/> for the specified <see cref="SwDmDocumentType"/> provided.</returns>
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
        /// Creates and connects to a new instance of the SolidWorks application.
        /// </summary>
        /// <returns>True if the appliction was succesfully launched, otherwise false.</returns>
        public bool Launch()
        {
            if (IsLoaded)
            {
                Message = "SolidWorks loaded";
                return true;
            }

            try
            {
                SwApp = (SldWorks)Activator.CreateInstance(Type.GetTypeFromProgID(SOLIDWORKSCONNECTION));

                if (swApp == null)
                {
                    throw new NullReferenceException(nameof(swApp));
                }

                //// Thread.Sleep(2000);

                swApp.Visible = true;

                swApp.DestroyNotify += SolidWorksClosing;

                Message = "SolidWorks launched";
                return true;
            }
            catch (Exception)
            {
                Message = "SolidWorks failed to launch";
                return false;
            }
        }

        /// <summary>
        /// Connects to an existing running instance of the SolidWorks application.
        /// </summary>
        /// <returns>True if the application was succesfully loaded, otherwise false.</returns>
        public bool Load()
        {
            if (IsLoaded)
            {
                Message = "Solidworks loaded";
                return true;
            }

            try
            {
                SwApp = (SldWorks)System.Runtime.InteropServices.Marshal.GetActiveObject(SOLIDWORKSCONNECTION);

                if (swApp == null)
                {
                    throw new NullReferenceException(nameof(swApp));
                }

                swApp.DestroyNotify += SolidWorksClosing;

                Message = "SolidWorks loaded";
                return true;
            }
            catch (Exception)
            {
                Message = "SolidWorks failed to load";
                return false;
            }
        }

        /// <summary>
        /// Activates a document within the SolidWorks application.
        /// </summary>
        /// <param name="fileName">The filename of the document to activate.</param>
        /// <returns>A <see cref="ModelDoc2"/> reference to the activated document.</returns>
        public ModelDoc2 ActivateDocument(string fileName)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }

            Message = string.Format("Activating {0}", fileName);

            int errors = 0;
            ModelDoc2 swModel = swApp.ActivateDoc3(fileName, true, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc, ref errors);

            return swModel;
        }

        /// <summary>
        /// Activates a document within the SolidWorks application.
        /// </summary>
        /// <param name="swModel">A <see cref="ModelDoc2"/> reference to the document to activate.</param>
        /// <returns>A <see cref="ModelDoc2"/> reference to the activated document.</returns>
        public ModelDoc2 ActivateDocument(ModelDoc2 swModel)
        {
            if (swModel == null)
            {
                return null;
            }

            return ActivateDocument(swModel.GetPathName());
        }

        /// <summary>
        /// Closes a document within the SolidWorks application.
        /// </summary>
        /// <param name="fileName">The filename of the document to close.</param>
        public void CloseDocument(string fileName)
        {
            swApp.CloseDoc(fileName);
        }

        /// <summary>
        /// Closes a document within the SolidWorks application.
        /// </summary>
        /// <param name="fileName">The filename of the document to close.</param>
        /// <param name="rebuild">A <see cref="bool"/> specifying if the document should be rebuilt before closing.</param>
        /// <param name="save">A <see cref="bool"/> specifying if the document should be saved before closing.</param>
        public void CloseDocument(string fileName, bool rebuild, bool save)
        {
            ModelDoc2 swModel = GetOpenDocument(fileName);
            CloseDocument(swModel, rebuild, save);
        }

        /// <summary>
        /// Closes a document within the SolidWorks application.
        /// </summary>
        /// <param name="swModel">A <see cref="ModelDoc2"/> reference to the document to close.</param>
        public void CloseDocument(ModelDoc2 swModel)
        {
            if (swModel is null)
            {
                return;
            }

            CloseDocument(swModel.GetPathName());
            swModel.Visible = false;
        }

        /// <summary>
        /// Closes a document within the SolidWorks application.
        /// </summary>
        /// <param name="swModel">A <see cref="ModelDoc2"/> reference to the document to close.</param>
        /// <param name="rebuild">A <see cref="bool"/> specifying if the document shoul dbe rebuilt before closing.</param>
        /// <param name="save">A <see cref="bool"/> specifying if the document should be saved before closing.</param>
        public void CloseDocument(ModelDoc2 swModel, bool rebuild, bool save)
        {
            if (swModel == null)
            {
                return;
            }

            if (rebuild)
            {
                swModel.EditRebuild3();
            }

            if (save)
            {
                SaveDocument(swModel);
            }

            CloseDocument(swModel);
        }

        /// <summary>
        /// Gets a document already open within the SolidWorks application.
        /// </summary>
        /// <param name="fileName">The filename of the already open document.</param>
        /// <returns>A <see cref="ModelDoc2"/> reference to the open document.</returns>
        public ModelDoc2 GetOpenDocument(string fileName)
        {
            if (swApp.GetDocumentCount() > 0)
            {
                return GetOpenDocuments().First(x => string.Compare(x.GetPathName(), fileName, true) == 0);
            }

            return null;
        }

        /// <summary>
        /// Gets a document already open within the SolidWorks application.
        /// </summary>
        /// <param name="fileName">The filename of the already open document.</param>
        /// <param name="configurationName">The configuration name within the document to activate.</param>
        /// <returns>A <see cref="ModelDoc2"/> reference to the open document.</returns>
        public ModelDoc2 GetOpenDocument(string fileName, string configurationName)
        {
            ModelDoc2 swModel = GetOpenDocument(fileName);

            if (swModel != null)
            {
                swModel.ShowConfiguration2(configurationName);
            }

            return swModel;
        }

        /// <summary>
        /// Gets a list of all of the documents open within the SolidWorks application.
        /// </summary>
        /// <returns>A <see cref="List{T}"/> of <see cref="ModelDoc2"/> reference to all of the documents open within the SolidWorks application.</returns>
        public List<ModelDoc2> GetOpenDocuments()
        {
            if (!IsLoaded || swApp.GetDocumentCount() == 0)
            {
                return new List<ModelDoc2>();
            }

            return new List<ModelDoc2>(swApp.GetDocuments());
        }

        /// <summary>
        /// Gets a list of filepaths for all of the documents open within the SolidWorks application.
        /// </summary>
        /// <returns>A <see cref="List{String}"/> containing filepaths for all of the documents open within the SolidWorks application.</returns>
        public List<string> GetOpenDocumentPaths()
        {
            return new List<string>(GetOpenDocuments().Select(x => x.GetPathName()));
        }

        /// <summary>
        /// Opens a document within the SolidWorks application.
        /// </summary>
        /// <param name="fileName">Filename of the document to open.</param>
        /// <param name="configurationName">Name of the configuration to open with the document is opened.</param>
        /// <returns>A <see cref="ModelDoc2"/> reference to the document that is opened.</returns>
        public ModelDoc2 OpenDocument(string fileName, string configurationName)
        {
            if (!File.Exists(fileName))
            {
                return null;
            }

            ModelDoc2 swModel = GetOpenDocument(fileName);

            if (swModel != null)
            {
                ActivateDocument(swModel);
                swModel.ShowConfiguration2(configurationName);
                return swModel;
            }

            swOpenDocOptions_e openOptions = swOpenDocOptions_e.swOpenDocOptions_Silent;
            int errors = 0;
            int warnings = 0;
            swModel = swApp.OpenDoc6(fileName, (int)GetDocumentType(fileName), (int)openOptions, configurationName, ref errors, ref warnings);

            ActivateDocument(swModel);

            return swModel;
        }

        /// <summary>
        /// Saves a document open within the SolidWorks application.
        /// </summary>
        /// <param name="swModel">A <see cref="ModelDoc2"/> reference to the document to save.</param>
        /// <returns>True if the document was succesfully saved, otherwise false.</returns>
        public static bool SaveDocument(ModelDoc2 swModel)
        {
            if (swModel is null)
            {
                return false;
            }

            swSaveAsOptions_e options = swSaveAsOptions_e.swSaveAsOptions_Silent;
            int errors = 0;
            int warnings = 0;

            return swModel.Save3((int)options, ref errors, ref warnings);
        }

        /// <summary>
        /// Saves a document open within the SolidWorks application.
        /// </summary>
        /// <param name="swModel">A <see cref="ModelDoc2"/> reference to the document to save.</param>
        /// <param name="rebuild">A <see cref="bool"/> specifying if the document should be rebuilt before saving.</param>
        /// <param name="close">A <see cref="bool"/> specifying if the document should be closed after saving.</param>
        /// <returns>True if the document was succesfully saved, otherwise false.</returns>
        public bool SaveDocument(ModelDoc2 swModel, bool rebuild, bool close)
        {
            if (swModel is null)
            {
                return false;
            }

            if (rebuild)
            {
                swModel.EditRebuild3();
            }

            bool retVal = SaveDocument(swModel);

            if (close)
            {
                CloseDocument(swModel);
            }

            return retVal;
        }

        /// <summary>
        /// Gets a list of the current search paths specified within the SolidWorks application.
        /// </summary>
        /// <returns>A list of search paths for the active SolidWorks application.</returns>
        public List<string> GetSearchPaths()
        {
            if (!IsLoaded)
            {
                return new List<string>();
            }

            List<string> paths = new List<string>();

            foreach (string path in swApp.GetUserPreferenceStringListValue((int)swUserPreferenceStringValue_e.swFileLocationsSearchPaths).Split(';'))
            {
                if (!paths.Contains(path))
                {
                    paths.Add(path);
                }
            }

            foreach (string path in swApp.GetUserPreferenceStringListValue((int)swUserPreferenceStringValue_e.swFileLocationsDocuments).Split(';'))
            {
                if (!paths.Contains(path))
                {
                    paths.Add(path);
                }
            }

            return paths;
        }

        /// <summary>
        /// When the SolidWorks application is closing, the API will call this method.
        /// </summary>
        /// <returns>An integer specifying any notification when the application was closed.</returns>
        private int SolidWorksClosing()
        {
            swApp.DestroyNotify -= SolidWorksClosing;
            swApp.ExitApp();
            SwApp = null;
            Message = "SolidWorks disconnected";

            return Convert.ToInt32(true);
        }
    }
}
