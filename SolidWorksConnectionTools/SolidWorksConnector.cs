using BaseObjects;
using BaseObjects.Interfaces;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swdocumentmgr;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidWorksConnectionTools
{
    public class SolidWorksConnector : NotifyableMessenger, IApplicationConnector
    {

        #region Constructors

        public SolidWorksConnector()
        {
            Load(false);
        }

        public SolidWorksConnector(SldWorks swApp)
        {
            SwApp = swApp;
        }

        #endregion

        #region Fields

        SldWorks swApp;

        const string SOLIDWORKSCONNECTION = "SldWorks.Application";

        public const string partExtension = ".sldprt";
        public const string assemblyExtension = ".sldasm";
        public const string drawingExtension = ".slddrw";

        #endregion

        #region Properties

        public SldWorks SwApp
        {
            get { return swApp; }
            private set { SetValue(value, ref swApp); }
        }

        public bool IsLoaded
        {
            get { return swApp != null; }
        }

        public int Version
        {
            get { return IsLoaded ? swApp.GetLatestSupportedFileVersion() : 0; }
        }

        #endregion

        #region Connections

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

                if (swApp == null) throw new NullReferenceException(nameof(swApp));

                //Thread.Sleep(2000);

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

                if (swApp == null) throw new NullReferenceException(nameof(swApp));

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

        public bool Load(bool force)
        {
            if (Load()) return true;

            if (force) return Launch();

            return false;
        }

        private int SolidWorksClosing()
        {
            swApp.DestroyNotify -= SolidWorksClosing;
            swApp.ExitApp();
            SwApp = null;
            Message = "SolidWorks disconnected";

            return Convert.ToInt32(true);
        }

        #endregion

        #region Document Access

        public ModelDoc2 ActivateDocument(string fileName)
        {
            if (!File.Exists(fileName)) return null;

            Message = string.Format("Activating {0}", fileName);

            int errors = 0;
            ModelDoc2 swModel = swApp.ActivateDoc3(fileName, true, (int)swRebuildOnActivation_e.swDontRebuildActiveDoc, ref errors);

            swActivateDocError_e swErrors = (swActivateDocError_e)errors;

            return swModel;
        }

        public ModelDoc2 ActivateDocument(ModelDoc2 swModel)
        {
            if (swModel == null) return null;
            return ActivateDocument(swModel.GetPathName());
        }

        public void CloseDocument(string fileName)
        {
            swApp.CloseDoc(fileName);
        }

        public void CloseDocument(string fileName, bool rebuild, bool save)
        {
            ModelDoc2 swModel = GetOpenDocument(fileName);
            CloseDocument(swModel, rebuild, save);
        }

        public void CloseDocument(ModelDoc2 swModel)
        {
            CloseDocument(swModel.GetPathName());
            if (swModel != null) swModel.Visible = false;
        }

        public void CloseDocument(ModelDoc2 swModel, bool rebuild, bool save)
        {
            if (swModel == null) return;

            if (rebuild) swModel.EditRebuild3();
            if (save) SaveDocument(swModel);

            CloseDocument(swModel);
        }

        public ModelDoc2 GetOpenDocument(string fileName)
        {
            if (swApp.GetDocumentCount() > 0)
            {
                foreach (ModelDoc2 swModel in swApp.GetDocuments())
                {
                    if (Compare(swModel.GetPathName(), fileName)) return swModel;
                }
            }

            return null;
        }

        public ModelDoc2 GetOpenDocument(string fileName, string configurationName)
        {
            ModelDoc2 swModel = GetOpenDocument(fileName);

            if (swModel != null) swModel.ShowConfiguration2(configurationName);

            return swModel;
        }

        public List<ModelDoc2> GetOpenDocuments()
        {
            List<ModelDoc2> openDocuments = new List<ModelDoc2>();

            if (!IsLoaded || swApp.GetDocumentCount() == 0) return openDocuments;

            foreach (ModelDoc2 swModel in swApp.GetDocuments())
            {
                openDocuments.Add(swModel);
            }

            return openDocuments;
        }

        public List<string> GetOpenDocumentPaths()
        {
            List<string> openDocuments = new List<string>();

            if (!IsLoaded || swApp.GetDocumentCount() == 0) return openDocuments;

            foreach (ModelDoc2 swModel in swApp.GetDocuments())
            {
                openDocuments.Add(swModel.GetPathName());
            }

            return openDocuments;
        }

        public ModelDoc2 OpenDocument(string fileName, string configurationName)
        {
            if (!File.Exists(fileName)) return null;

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

            swFileLoadError_e swErrors = (swFileLoadError_e)errors;
            swFileLoadWarning_e swWarnings = (swFileLoadWarning_e)warnings;

            ActivateDocument(swModel);

            return swModel;
        }

        public bool SaveDocument(ModelDoc2 swModel)
        {
            swSaveAsOptions_e options = swSaveAsOptions_e.swSaveAsOptions_Silent;
            int errors = 0;
            int warnings = 0;

            bool saved = swModel.Save3((int)options, ref errors, ref warnings);

            swFileSaveError_e swErrors = (swFileSaveError_e)errors;
            swFileSaveWarning_e swWarnings = (swFileSaveWarning_e)warnings;

            return saved;
        }

        public bool SaveDocument(ModelDoc2 swModel, bool rebuild, bool close)
        {
            if (rebuild) swModel.EditRebuild3();
            bool retVal = SaveDocument(swModel);

            if (close) CloseDocument(swModel);

            return retVal;
        }

        #endregion

        #region Utilities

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

        public List<string> GetSearchPaths()
        {
            List<string> paths = new List<string>();

            if (!IsLoaded) return paths;

            paths.AddRange(GetSearchPaths(swApp.GetUserPreferenceStringValue((int)swUserPreferenceStringValue_e.swFileLocationsSearchPaths)));
            paths.AddRange(GetSearchPaths(swApp.GetUserPreferenceStringValue((int)swUserPreferenceStringValue_e.swFileLocationsDocuments)));

            return paths;
        }

        private List<string> GetSearchPaths(string searchString)
        {
            List<string> paths = new List<string>();

            if (string.IsNullOrEmpty(searchString)) return paths;

            foreach (string path in searchString.Split(';'))
            {
                if (!paths.Contains(path)) paths.Add(path);
            }

            return paths;
        }

        #endregion

    }
}
