using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Prepare_Documents.SolidWorksTools;
using System.IO;
using Microsoft.Win32;

namespace Prepare_Documents.DocumentManager
{
    public class DocumentLoader : DocumentReader
    {
        const string FILEFILTER = "SolidWorks files|*.sldprt;*.sldasm;*.slddrw|Parts|*.sldprt|Assemblies|*.sldasm";

        /// <summary>
        /// Create a new DocumentLoader object
        /// </summary>
        /// <param name="dmConnector">DocumentManagerConnector object</param>
        /// <param name="swConnector">SolidWorksConnector object</param>
        /// <param name="masterNode">Top Level ComponentNode object</param>
        public DocumentLoader(DocumentManagerConnector dmConnector, SolidWorksConnector swConnector, ComponentNode masterNode) : base(dmConnector, swConnector, masterNode)
        { }

        /// <summary>
        /// Select and load a directory of SolidWorks files including sub directories
        /// </summary>
        public void LoadDirectory()
        {
            Message = "Choose a directory to read";

            System.Windows.Forms.FolderBrowserDialog dialog = new System.Windows.Forms.FolderBrowserDialog() { Description = "Select a folder to read" };
            if (dialog.ShowDialog() == System.Windows.Forms.DialogResult.OK) { LoadDirectory(dialog.SelectedPath); }
        }

        /// <summary>
        /// Load a directory of SolidWorks files as ComponentNodes
        /// </summary>
        /// <param name="directoryPath">Path of the directory to load</param>
        public void LoadDirectory(string directoryPath)
        {
            //check that the selected directory exists
            if (!Directory.Exists(directoryPath))
            {
                Message = "Path does not exists: " + directoryPath;
                return;
            }

            //get a total count of assembly and part documents within the directory
            int count = Directory.EnumerateFiles(directoryPath, "*.sldasm", SearchOption.AllDirectories).Count();
            count += Directory.EnumerateFiles(directoryPath, "*.sldprt", SearchOption.AllDirectories).Count();

            Message = string.Format("Reading {0} files from {1}", count, directoryPath);

            //start by loading all of the assemblies first
            //this produces and overall faster loading time
            LoadDocuments(Directory.EnumerateFiles(directoryPath, "*.sldasm", SearchOption.AllDirectories).OrderBy(f => f));
            //load all of the part documents
            LoadDocuments(Directory.EnumerateFiles(directoryPath, "*.sldprt", SearchOption.AllDirectories).OrderBy(f => f));

            //notify the user of the results
            Message = string.Format("Finished reading {0} files from {1}.", count, directoryPath);
        }

        /// <summary>
        /// Load a document to create a ComponentNode
        /// </summary>
        /// <param name="filePath">Filepath of the document to load</param>
        public void LoadDocument(string filePath)
        {
            LoadDocument(new ComponentNode(filePath));
        }

        /// <summary>
        /// Load a document to create a ComponentNode
        /// </summary>
        /// <param name="filePath">Filepath of the document to load</param>
        /// <param name="configurationName">Configuration of the SolidWorks document to load</param>
        /// <param name="configurationId">Configuration ID of the SolidWorks document to load</param>
        public void LoadDocument(string filePath, string configurationName, int configurationId)
        {
            LoadDocument(new ComponentNode(filePath, configurationName, configurationId));
        }

        /// <summary>
        /// Load a document to create a ComponentNode
        /// </summary>
        /// <param name="filePath">Filepath of the document to load</param>
        /// <param name="parentNode">ComponentNode to attach the new node to</param>
        public void LoadDocument(string filePath, ComponentNode parentNode)
        {
            LoadDocument(new ComponentNode(filePath), parentNode);
        }

        /// <summary>
        /// Load a document to create a ComponentNode
        /// </summary>
        /// <param name="filePath">Filepath of the document to load</param>
        /// <param name="configurationName">Configuration Name of the SolidWorks file to use</param>
        /// <param name="configurationID">Configuration ID of teh SolidWorks file to use</param>
        /// <param name="parentNode">ComponentNode to attach the new Node to</param>
        public void LoadDocument(string filePath, string configurationName, int configurationID, ComponentNode parentNode)
        {
            LoadDocument(new ComponentNode(filePath, configurationName, configurationID), parentNode);
        }

        /// <summary>
        /// Load a ComponentNode's Document
        /// </summary>
        /// <param name="node">Node to load</param>
        public void LoadDocument(ComponentNode node)
        {
            LoadDocument(node, masterNode);
        }

        /// <summary>
        /// Load a ComponentNode's Document
        /// </summary>
        /// <param name="node">Node to load document from</param>
        /// <param name="parentNode">ComponentNode to attach Node to</param>
        public void LoadDocument(ComponentNode node, ComponentNode parentNode)
        {
            ReadDocument(node, dmConnector.GetDocument(node.FilePath), new List<ComponentNode>() { parentNode }, false);
        }

        /// <summary>
        /// Load selected SolidWorks documents to create ComponentNodes
        /// </summary>
        public void SelectDocumentToLoad()
        {
            Message = "Select files to read";

            //create a file open dialog box
            OpenFileDialog dialog = new OpenFileDialog() { Title = "Select SolidWorks files to load", Filter = FILEFILTER, Multiselect = true };

            //if the user cancels or selects no files
            if (!(bool)dialog.ShowDialog())
            {
                Message = "No files selected";
                return;
            }

            //for each file selected
            foreach (string filePath in dialog.FileNames)
            {
                //read the document
                ReadDocument(new ComponentNode(filePath), dmConnector.GetDocument(filePath), new List<ComponentNode>() { masterNode }, true);
            }

            //report that the files are finished
            Message = string.Format("Finished reading {0} files.", dialog.FileNames.Count());
        }

        /// <summary>
        /// Load multiple documents as ComponentNodes
        /// </summary>
        /// <param name="filePaths">filePaths to load</param>
        public void LoadDocuments(IEnumerable<string> filePaths)
        {
            //for each provided filepath
            foreach (string path in filePaths)
            {
                LoadDocument(path);
            }
        }

        /// <summary>
        /// Load SolidWorks documents as ComponentNodes
        /// </summary>
        public void LoadSolidWorksDocuments()
        {
            //notify that the document will be read
            Message = "Reading documents open in SolidWorks";

            //get a list of the documents open in SolidWorks
            List<SolidWorksDocumentInfo> documents = swConnector.GetOpenDocumentInformation();
            Message = string.Format("Reading {0} documents open in SolidWorks", documents.Count);

            //for each node in nodes
            foreach (SolidWorksDocumentInfo documentInfo in documents)
            {
                //load the node's document
                LoadDocument(documentInfo.FilePath, documentInfo.ConfigurationName, documentInfo.ConfigurationID);
            }

            //report that the documents have finished reading
            Message = string.Format("Finished reading {0} documents open in SolidWorks", documents.Count);
        }

    }
}
