using BaseObjects;
using BaseObjects.Interfaces;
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
    public class DocumentManagerConnector : NotifyableMessenger, IApplicationConnector
    {

        #region Constructors

        public DocumentManagerConnector()
        {
            Load();
        }

        public DocumentManagerConnector(SwDMApplication4 dmApp)
        {
            DmApp = dmApp;
        }

        #endregion

        #region Fields

        SwDMApplication4 dmApp;
        List<string> searchPaths = new List<string>();

        const string DOCMANAGERLICENSE = "DSSOLIDWORKS:swdocmgr_general-11785-02051-00064-33793-08504-34307-00007-09968-22652-49825-39292-24451-06690-53884-61442-00819-03241-32119-37790-03110-41092-23936-19728-15693-09521-23825-18749-19757-14337-26722-56410-60638-25690-25184-1087";

        public const string partExtension = ".sldprt";
        public const string assemblyExtension = ".sldasm";
        public const string drawingExtension = ".slddrw";

        #endregion

        #region Properties

        public SwDMApplication4 DmApp
        {
            get { return dmApp; }
            private set { SetValue(value, ref dmApp); }
        }

        public bool IsLoaded
        {
            get { return dmApp != null; }
        }

        public int Version
        {
            get { return IsLoaded ? dmApp.GetLatestSupportedFileVersion() : 0; }
        }

        #endregion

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
                if (factory == null) throw new NullReferenceException(nameof(SwDMClassFactory));

                DmApp = (SwDMApplication4)factory.GetApplication(DOCMANAGERLICENSE);
                if (dmApp == null) throw new NullReferenceException(nameof(SwDMApplication4));

                Message = "Document Manager loaded";
                return true;
            }
            catch (Exception)
            {
                Message = "Document Manager failed to load";
                return false;
            }
        }

        #region Document Access

        public SwDMDocument21 GetDocument(string fileName)
        {
            SwDmDocumentOpenError result = SwDmDocumentOpenError.swDmDocumentOpenErrorNone;
            SwDMDocument21 dmDocument = (SwDMDocument21)dmApp.GetDocument(fileName, GetDocumentType(fileName), true, out result);
            return dmDocument;
        }

        public SwDMDocument21 GetDocumentFromComponent(SwDMComponent9 dmComponent)
        {
            if (dmComponent == null) return null;

            if (!dmComponent.IsVirtual) return GetDocument(dmComponent.PathName);

            SwDmDocumentOpenError result = SwDmDocumentOpenError.swDmDocumentOpenErrorNone;
            SwDMDocument21 dmDocument = (SwDMDocument21)dmComponent.GetDocument2(true, GetSearchOption(), out result);

            return dmDocument;
        }

        public SwDMExternalReferenceOption2 GetExternalReferenceOption(string configurationName)
        {
            SwDMExternalReferenceOption2 dmExtRefOpt = dmApp.GetExternalReferenceOptionObject2();
            dmExtRefOpt.SearchOption = GetSearchOption();
            dmExtRefOpt.NeedSuppress = true;
            dmExtRefOpt.Configuration = configurationName;

            return dmExtRefOpt;
        }

        public SwDMSearchOption GetSearchOption()
        {
            SwDMSearchOption dmSearchOption = dmApp.GetSearchOptionObject();

            foreach (string path in searchPaths)
            {
                dmSearchOption.AddSearchPath(path);
            }

            return dmSearchOption;
        }

        #endregion

        #region Utilities

        public void AddSearchPath(string path)
        {
            if (!searchPaths.Contains(path)) searchPaths.Add(path);
        }

        public void AddSearchPaths(IEnumerable<string> paths)
        {
            foreach (string path in paths)
            {
                AddSearchPath(path);
            }
        }

        public static SwDmDocumentType GetDocumentType(string filePath)
        {
            switch (Path.GetExtension(filePath).ToLower())
            {
                case partExtension:
                    return SwDmDocumentType.swDmDocumentPart;
                case assemblyExtension:
                    return SwDmDocumentType.swDmDocumentAssembly;
                case drawingExtension:
                    return SwDmDocumentType.swDmDocumentDrawing;
                default:
                    return SwDmDocumentType.swDmDocumentUnknown;
            }
        }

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

        #endregion

    }
}
