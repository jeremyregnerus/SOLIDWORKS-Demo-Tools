using Prepare_Documents.Base;
using Prepare_Documents.SolidWorksTools;
using Prepare_Documents.Views;
using SolidWorks.Interop.swdocumentmgr;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Prepare_Documents.DocumentManager
{
    /// <summary>
    /// Document Reader can read References and Create Component Nodes from SolidWorks Files
    /// </summary>
    public class DocumentReader : NotifyableObject
    {
        /// <summary>
        /// Create a new DocumentReader
        /// </summary>
        /// <param name="dmConnector">DocumentManagerConnector object</param>
        /// <param name="swConnector">SolidWorksConnector object</param>
        /// <param name="masterNode">Top Level ComponentNode object</param>
        public DocumentReader(DocumentManagerConnector dmConnector, SolidWorksConnector swConnector, ComponentNode masterNode)
        {
            this.dmConnector = dmConnector;
            this.swConnector = swConnector;
            this.masterNode = masterNode;
        }

        #region Fields

        protected SolidWorksConnector swConnector;
        protected DocumentManagerConnector dmConnector;
        protected ComponentNode masterNode;

        #endregion

        /// <summary>
        /// Check if a Node Matching a supplied node exists in a variety of places
        /// Also searches for potential circular references within the Component Node structure
        /// </summary>
        /// <param name="node">Component Node to compare against</param>
        /// <param name="parentNode">Paret Component Node of the Node to compare against</param>
        /// <returns>Returns True if a Match or a Copy was made, false otherwise</returns>
        private bool CheckForMatchingNodes(ComponentNode node, List<ComponentNode> nodeParents)
        {
            //get the immediate parent of the node
            ComponentNode parentNode = nodeParents[nodeParents.Count - 1];


            //determine if the immediate parentNode is the masterNode
            if (parentNode == masterNode)
            {
                //if it is, also check to see if there is a node created from this file path already
                if (masterNode.ContainsPath(node.FilePath, true)) return true;

                //if there is no matching filepath, then no nodes matching this exist
                return false;
            }

            //from here on, we know that the node is not being added to master node

            //check to see if the new node's filepath is in the nodeParents
            //if it does return true, as this node needs to be discarded
            if (nodeParents.Any(n => Compare(n.FilePath, node.FilePath))) return true;

            //check if the exact same node already exists in the current parentNode
            //this eliminates duplicates within the same parent
            if (parentNode.ContainsMatchingNode(node, false)) return true;

            //check to see if the masterNode contains a matching node waiting for a parent
            ComponentNode existingNode = masterNode.GetExistingNode(node, false);
            if (existingNode != null)
            {
                //the node exists at the masterNode level
                //create an instance of it within the current parentNode
                parentNode.Components.Add(existingNode);

                //remove the previous instance from the masternode, eliminating the unneeded duplicate
                masterNode.Components.Remove(existingNode);

                //return true, as no further action is needed
                return true;
            }

            //check to see if a matching node exists anywhere within the tree
            existingNode = masterNode.GetExistingNode(node, true);
            if (existingNode != null)
            {
                //add an instance of the node to the current parent
                parentNode.Components.Add(existingNode);
                return true;
            }

            //check to see if there was a node with a matching filename in the master node
            if (masterNode.ContainsPath(node.FilePath, false))
            {
                //if there is remove it from the master node as it is no longer needed there
                masterNode.Components.Remove(masterNode.Components.First(n => Compare(n.FilePath, node.FilePath)));
            }

            return false;
        }

        private void FixSpeedPakAssembly(ComponentNode node, string virtualConfigurationParentName, ComponentNode parentNode)
        {
            //if the component node is virtual
            if (node.IsVirtual)
            {
                //need to open the parent document
                Message = string.Format("Opening {0}, which is the Parent Assembly of a Virtual SpeedPak file", node.CurrentParent.DocumentName);
                //wait one second to ensure that this message is recieved
                System.Threading.Thread.Sleep(1000);

                //need to get the current filepath for the document
                //this will open the parent assembly document in SolidWorks
                List<string> virtualComponentPaths = swConnector.GetVirtualComponentList(node.CurrentParent.FilePath, node.CurrentParent.ConfigurationName, false, false);
                node.FilePath = virtualComponentPaths.First(s => Compare(Path.GetFileName(s), Path.GetFileName(node.FilePath)));
            }

            //notify the user of a long running task
            Message = string.Format("Loading {0}, which is saved in a SpeedPak Configuration to provide full reference information", node.DocumentName);
            //wait one second to ensure that this message is recieved
            System.Threading.Thread.Sleep(1000);

            //open the specified filepath to the specified configuration, then save the document
            swConnector.SaveModelDoc(swConnector.OpenModelDoc(node.FilePath, virtualConfigurationParentName), true, true);
        }

        /// <summary>
        /// Gets the specified Configuration of a DocumentManager Document based on criteria
        /// If node contains a Configuration it will use that configuration
        /// If askForConfiguration, the user will be promted to specify a Configuration
        /// Otherwise the Active Configuration will be used
        /// If the Document was saved as a SpeedPak file, this will also determine if that file should be ignored, fixed or left as-is
        /// </summary>
        /// <param name="node">ComponentNode representation of the Document</param>
        /// <param name="dmDocument">DocumentManager Document to get the Configuration from</param>
        /// <param name="askForConfiguration">Specifies if the user should be promted to select a Configuration</param>
        /// <returns></returns>
        private SwDMConfiguration14 GetConfiguration(ComponentNode node, ref SwDMDocument21 dmDocument, bool askForConfiguration = false)
        {
            //get the active configuration in the document
            SwDMConfiguration14 dmConfiguration = (SwDMConfiguration14)dmDocument.ConfigurationManager.GetConfigurationByName(dmDocument.ConfigurationManager.GetActiveConfigurationName());

            //flag if the active configuration is speekpak, or if the document was saved as speedpak
            node.IsSavedAsSpeedPak = dmConfiguration.IsSpeedPak();

            //get a list of configurations in the file
            List<string> configNames = new List<string>(dmDocument.ConfigurationManager.GetConfigurationNames());

            //check if the user is to select a configuration
            if (askForConfiguration)
            {
                //create the new dialog box
                SelectConfigurationView dialog = new SelectConfigurationView(node.DocumentName, configNames);
                //set the initial configuration to the current active configuration in the document
                dialog.SelectedConfiguration = dmConfiguration.Name2;

                //if the user dismisses the dialog box, return nothing
                if (!(bool)dialog.ShowDialog()) return null;

                //get the selected configuration name from the dialog
                node.ConfigurationName = dialog.SelectedConfiguration;

                //get the specified configuration and return it
                return GetConfiguration(node, ref dmDocument);
            }

            //if the document contains the configuration name specified in the node
            if (configNames.Contains(node.ConfigurationName))
            {
                //get the configuration with the matching name
                dmConfiguration = (SwDMConfiguration14)dmDocument.ConfigurationManager.GetConfigurationByName(node.ConfigurationName);

                //get the configuration's ID
                node.ConfigurationId = dmConfiguration.GetID();

                //return the configuration
                return dmConfiguration;
            }

            //if the configuration could not be found, look for one with a matching ID
            foreach (string configName in configNames)
            {
                dmConfiguration = (SwDMConfiguration14)dmDocument.ConfigurationManager.GetConfigurationByName(configName);
                if (dmConfiguration.GetID() == node.ConfigurationId)
                {
                    //if the id matches, update the configuration name
                    node.ConfigurationName = dmConfiguration.Name;
                    //then return it
                    return dmConfiguration;
                }
            }

            //if all else fails, get the active configuration
            dmConfiguration = (SwDMConfiguration14)dmDocument.ConfigurationManager.GetConfigurationByName(dmDocument.ConfigurationManager.GetActiveConfigurationName());
            //update the nodes Configuration Name and ID
            node.ConfigurationName = dmConfiguration.Name2;
            node.ConfigurationId = dmConfiguration.GetID();

            return dmConfiguration;
        }

        /// <summary>
        /// Returns a full path of a missing file from a list of filepaths if the filenames match
        /// </summary>
        /// <param name="missingPath">FileName to find</param>
        /// <param name="referenceFilePaths">List of Filepaths to search within</param>
        /// <returns>New full filepath matching the missingPath's filename</returns>
        private string FindReplacementFilePath(string missingPath, List<string> referenceFilePaths)
        {
            foreach (string filePath in referenceFilePaths)
            {
                //check if the filenames match, if so, return the new full filepath
                if (Compare(Path.GetFileName(filePath), Path.GetFileName(missingPath))) return filePath;
            }

            //if no match could be found, return the original missingPath name
            return missingPath;
        }

        /// <summary>
        /// Reads the external references of an Assembly DocumentManager Document
        /// </summary>
        /// <param name="node">ComponentNode of the Assembly Document</param>
        /// <param name="dmDocument">DocumentManager of the Assembly</param>
        /// <param name="dmConfiguration">DocumentManager Configuration of the Assembly</param>
        /// <param name="externalReferences">ExternalReferencesOption2 object from the DocumentManager</param>
        private void ReadAssemblyReferences(ComponentNode node, SwDMConfiguration14 dmConfiguration, SwDMExternalReferenceOption2 externalReferences)
        {
            if (dmConfiguration == null) return;

            //for each Component within the Assembly
            foreach (SwDMComponent9 dmComponent in dmConfiguration.GetComponents())
            {
                ReadComponent(dmComponent, nodePath, externalReferences);
            }
        }

        /// <summary>
        /// Reads a DocumentManager component and created a node for it
        /// </summary>
        /// <param name="dmComponent">DocumentManager Component to read</param>
        /// <param name="nodePath">Current NodePath for the Component</param>
        /// <param name="externalReferences">List of External References from the parent assembly</param>
        private void ReadComponent(SwDMComponent9 dmComponent, List<ComponentNode> nodePath, List<string> externalReferences)
        {
            if (dmComponent.IsSuppressed() && !Properties.Settings.Default.IncludeSuppressedComponents && !Properties.Settings.Default.IgnoreConfigurations) return;

            ComponentNode node = new ComponentNode()
            {
                FilePath = dmComponent.PathName,
                ConfigurationName = dmComponent.ConfigurationName,
                ConfigurationId = dmComponent.ConfigurationID,
                IsVirtual = dmComponent.IsVirtual
            };

            if (!node.IsValidType) return;

            if (node.IsVirtual && !Properties.Settings.Default.IncludeVirtualComponents) return;

            if (!node.FileExists) node.FilePath = FindReplacementFilePath(node.FilePath, externalReferences);

            if (!node.FileExists && !Properties.Settings.Default.IncludeMissingComponents) return;

            if (node.IsVirtual)
            {
                ReadDocument(node, nodePath, dmConnector.GetDocumentFromVirtualComponent(dmComponent), false);
            }
            else
            {
                ReadDocument(node, nodePath, dmConnector.GetDocument(node.FilePath), false);
            }
        }

        /// <summary>
        /// Reads the External References from a DocumentManager Document
        /// This is a simple method that does not contain information such as suppression or virtual states
        /// </summary>
        /// <param name="node">ComponentNode representation of the document</param>
        /// <param name="dmDocument">DocumentManager Document to read the external references from</param>
        /// <param name="externalReferences">DocumentManager External ReferenceOption object</param>
        private void ReadComponentReferences(ComponentNode node, SwDMDocument21 dmDocument, SwDMExternalReferenceOption2 externalReferences)
        {
            List<string> referencedComponents = new List<string>(externalReferences.ExternalReferences);
            List<string> referencedConfigurations = new List<string>(externalReferences.ReferencedConfigurations);

            for (int i = 0; i < referencedComponents.Count; i++)
            {
                ReadDocument(new ComponentNode(referencedComponents[i], referencedConfigurations[i]), node, dmConnector.GetDocument(referencedComponents[i]));
            }
        }

        /// <summary>
        /// Reads a DocumentManager Document and processes the Node associated with it
        /// </summary>
        /// <param name="node">ComponentNode associated with the DocumentManager Document</param>
        /// <param name="parentNode">Parent ComponentNode of the Document's Node to which it will be attached</param>
        /// <param name="dmDocument">Document Manager Document to read</param>
        /// <param name="askForConfiguration">Specifies if the user should be prompted to select a configuration</param>
        protected void ReadDocument(ComponentNode node, SwDMDocument21 dmDocument, List<ComponentNode> parentNodes, bool askForConfiguration = false)
        {
            Message = "Reading " + node.DocumentName;

            try
            {
                //if the node is not a valid type, exit
                if (!node.IsValidType) return;

                //if no document was provided
                if (dmDocument == null)
                {
                    //try to open the document
                    dmDocument = dmConnector.GetDocument(node.FilePath);

                    //if the document is still not able to open, throw an exception
                    if (dmDocument == null) throw new NullReferenceException(nameof(dmDocument));
                }

                //get the configuration file from the document, even if configurations are being ignored
                SwDMConfiguration14 dmConfiguration = GetConfiguration(node, parentNode, ref dmDocument, askForConfiguration);

                //if no configuration was found, exit
                if (dmConfiguration == null) return;

                //look for an existing matching node, if one is found, exit
                if (CheckForMatchingNodes(node, parentNode)) return;

                //at this point, the node needs to be processed, and information from the SolidWorks file read

                //Get the custom property that contains the version information
                SwDmCustomInfoType propertyType = SwDmCustomInfoType.swDmCustomInfoText;
                //if configurations are being ignored
                if (Properties.Settings.Default.IgnoreConfigurations)
                {
                    //check the document custom properties
                    node.Version = dmDocument.GetCustomProperty2(Properties.Settings.Default.VersionProperty, out propertyType);
                }
                else
                {
                    //otherwise check the configuration specific properties
                    node.Version = dmConfiguration.GetCustomProperty2(Properties.Settings.Default.VersionProperty, out propertyType);
                }

                //check if the file is a toolbox component
                node.IsToolBox = dmDocument.ToolboxPart != SwDmToolboxPartType.swDmNotAToolboxPart;
                //if toolbox components are being ignore, dismiss this node
                if (node.IsToolBox && !Properties.Settings.Default.IncludeToolboxComponents) return;

                //add the current node to the Parent Node
                parentNode.Components.Add(node);

                //read the document's references
                ReadDocumentReferences(node, dmDocument, dmConfiguration);
            }
            catch (Exception ex)
            {
                //if an exception is 
                //if (node.FileExists) node.HasErrors = true;
                node.HasErrors = true;
                node.ErrorMessage = ex.Message;

                //if nodes with errors are being ignored, exit
                if (!Properties.Settings.Default.IncludeNodesWithErrors) return;

                //check if the node has already been added, if so, add the node and finish
                if (!CheckForMatchingNodes(node, parentNode)) parentNode.Components.Add(node);
            }
            finally
            {
                //this ensures that the document is always closed when finished with this method
                if (dmDocument != null) dmDocument.CloseDoc();
            }
        }

        /// <summary>
        /// Reads the Document References of the DocumentManager document
        /// </summary>
        /// <param name="node">ComponentNode representation of the DocumentManager document</param>
        /// <param name="dmDocument">DocumentManager document to read the external references from</param>
        /// <param name="dmConfiguration">DocumentManager Configuration to read the external references from</param>
        private void ReadDocumentReferences(ComponentNode node, SwDMDocument21 dmDocument, SwDMConfiguration14 dmConfiguration)
        {
            //get the external reference container from the DocumentManagerConnector
            SwDMExternalReferenceOption2 externalReferences = dmConnector.GetExternalReferenceOption(dmConfiguration.Name2);

            //get the external references from the document
            dmDocument.GetExternalFeatureReferences2(externalReferences);

            //if there are no external references, exit
            if (externalReferences.ExternalReferences == null) return;

            //if the document is an assembly
            if (node.DocumentType == SwDmDocumentType.swDmDocumentAssembly)
            {
                //read the assembly component references
                ReadAssemblyConfigurationReferences(node, dmDocument, dmConfiguration, externalReferences);
            }
            else
            {
                //read the references of the component, for parts
                ReadComponentReferences(node, dmDocument, externalReferences);
            }
        }

    }

}
