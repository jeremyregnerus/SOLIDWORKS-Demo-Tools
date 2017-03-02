using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swdocumentmgr;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Prepare_Documents.SolidWorksTools
{
    public class SolidWorksConnector : NotifyableObject
    {

        /// <summary>
        /// Get Information about the Open Documents in SolidWorks
        /// </summary>
        /// <returns>List of Document Information for documents open in SolidWorks</returns>
        public List<SolidWorksDocumentInfo> GetOpenDocumentInformation()
        {
            List<SolidWorksDocumentInfo> docInfo = new List<SolidWorksDocumentInfo>();

            foreach (ModelDoc2 swModelDoc in GetOpenDocuments())
            {
                docInfo.Add(new SolidWorksDocumentInfo(swModelDoc.GetPathName(), swModelDoc.ConfigurationManager.ActiveConfiguration.Name, swModelDoc.ConfigurationManager.ActiveConfiguration.GetID()));
            }

            return docInfo;
        }

        /// <summary>
        /// Get's a list of filepaths for virtual components within the assembly
        /// </summary>
        /// <param name="swAssembly">SolidWorks Assembly Document</param>
        /// <param name="includeChildren">True if all components in the assembly should be checked for virual</param>
        /// <returns>A list of FilePaths that are virtual</returns>
        public List<string> GetVirtualComponentList(AssemblyDoc swAssembly, bool includeChildren)
        {
            List<string> virtualComponents = new List<string>();

            if (swAssembly == null) return virtualComponents;

            foreach (Component2 swComponent in swAssembly.GetComponents(!includeChildren))
            {
                if (swComponent.IsVirtual && !virtualComponents.Any(s => Compare(s, swComponent.GetPathName())))
                {
                    virtualComponents.Add(swComponent.GetPathName());
                }
            }

            return virtualComponents;
        }

        /// <summary>
        /// Get's a list of filepaths for the virtual components within an assembly
        /// Opens the assembly if it is not open
        /// </summary>
        /// <param name="assemblyPath">Path if the AssemblyDocument</param>
        /// <param name="includeChildren">Specified if children should be included</param>
        /// <returns>List of ComponentPaths of Virtual Components in the Assembly</returns>
        public List<string> GetVirtualComponentList(string assemblyPath, string configurationName, bool includeChildren, bool closeDocument)
        {
            if (GetDocumentType(assemblyPath) != swDocumentTypes_e.swDocASSEMBLY) throw new ArgumentException(string.Format("{0} is not an Assembly Document", assemblyPath));

            AssemblyDoc swAssembly = (AssemblyDoc)OpenModelDoc(assemblyPath, configurationName);
            List<string> virtualComponents = GetVirtualComponentList(swAssembly, includeChildren);

            if (closeDocument) CloseModelDoc((ModelDoc2)swAssembly, true, true);

            return virtualComponents;
        }

        public void SaveSolidWorksFileInNonSpeedPakConfiguration(string filePath)
        {
            if (!File.Exists(filePath)) return;

            if (GetDocumentType(filePath) != swDocumentTypes_e.swDocASSEMBLY) return;

            ModelDoc2 swModelDoc = OpenModelDoc(filePath, "");
            Configuration swConfiguration = swModelDoc.ConfigurationManager.ActiveConfiguration;

            if (swConfiguration.IsSpeedPak())
            {
                swConfiguration = swConfiguration.GetParent();
                swModelDoc.ShowConfiguration2(swConfiguration.Name);
            }

            SaveModelDoc(swModelDoc, true, true);
        }




    }
}
