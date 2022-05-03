// <copyright file="Tree.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using JSR.BaseClassLibrary;
using SolidWorks.Interop.swdocumentmgr;
using SolidWorksConnectionTools;

namespace SolidWorksTree
{
    /// <summary>
    /// Manages Nodes and Items.
    /// </summary>
    public class Tree : BaseClass
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="Tree"/> class.
        /// </summary>
        public Tree()
        {
            Connector = new DocumentManagerConnector();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Tree"/> class.
        /// </summary>
        /// <param name="connector">SolidWorks Document Manager to process Tree, Node and Items.</param>
        public Tree(DocumentManagerConnector connector)
        {
            Connector = connector;
        }

        /// <summary>
        /// Gets or sets the document manager used by the Tree, Node and Item objects.
        /// </summary>
        public DocumentManagerConnector Connector { get; set; }

        /// <summary>
        /// Gets the Master Node that manages the Tree structure.
        /// </summary>
        public Node<Item> MasterNode { get; } = new Node<Item>(new Item("MASTER"));

        /// <summary>
        /// Gets a collection of the Items within the tree.
        /// </summary>
        public BaseCollection<Item> Items { get; } = new BaseCollection<Item>();

        /// <summary>
        /// Adds a Root Node to the Master Node.
        /// </summary>
        /// <param name="filePath">Filepath to create Node from.</param>
        /// <returns>True if the item was added to the RootNode, false if otherwise.</returns>
        public bool AddRootNode(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                throw new ArgumentNullException(nameof(filePath));
            }

            return AddRootNode(new Item(filePath));
        }

        /// <summary>
        /// Adds a Root Node to the Master Node.
        /// </summary>
        /// <param name="node">Node to add.</param>
        /// <returns>True if the item was added to the RootNode, false if otherwise.</returns>
        public bool AddRootNode(Node<Item> node)
        {
            if (!node.Item.IsAssembly || node.Item.IsPart || MasterNode.ItemExists(node.Item, true, false))
            {
                return false;
            }

            if (MasterNode.AddChild(node, true))
            {
                GetNodeInformation(node);
            }

            return false;
        }

        /// <summary>
        /// Adds a Root Node to the Master Node.
        /// </summary>
        /// <param name="item">Item to create the Node from.</param>
        /// <returns>True if the item was added to the RootNode, false if otherwise.</returns>
        public bool AddRootNode(Item item)
        {
            return AddRootNode(new Node<Item>(item));
        }

        /// <summary>
        /// Adds multiple Nodes to the Root of the Master Node.
        /// </summary>
        /// <param name="filePaths">List of filepaths to create Nodes from.</param>
        /// <returns>A list of <see cref="bool"/> values in order indicating if the file was added as a Root Node.</returns>
        public List<bool> AddRoots(IEnumerable<string> filePaths)
        {
            List<bool> rootsAdded = new List<bool>();

            foreach (string filePath in filePaths)
            {
                rootsAdded.Add(AddRootNode(filePath));
            }

            return rootsAdded;
        }

        private void GetNodeInformation(Node<Item> node)
        {
            if (Items.Contains(node.Item))
            {
                throw new InvalidOperationException($"The item {node.Item.FilePath} has already been processed.");
            }

            Items.Add(node.Item);

            if (!node.Item.Exists)
            {
                return;
            }

            SwDMDocument27 document = Connector.GetDocument(node.Item.FilePath);

            if (document == null)
            {
                return;
            }

            node.Item.IsToolbox = document.ToolboxPart == SwDmToolboxPartType.swDmNotAToolboxPart;

            SwDMSearchOption searchOption = Connector.GetSearchOption();
            searchOption.SearchFilters = (int)SwDmSearchFilters.SwDmSearchExternalReference + (int)SwDmSearchFilters.SwDmSearchSubfolders;

            string[] externalReferences = document.GetAllExternalReferences5(searchOption, out object brokenReferences, out object virtualReferences, out _, out _);

            if (externalReferences == null || externalReferences.Length == 0)
            {
                return;
            }

            for (int i = 0; i < externalReferences.Length - 1; i++)
            {
                if (((SwDmReferenceStatus[])brokenReferences)[i] == SwDmReferenceStatus.swDmReferenceStatusBroken)
                {
                    continue;
                }

                Item item = new Item(externalReferences[i]) { IsVirtual = ((bool[])virtualReferences)[i] };

                if (node.ItemExists(item, false, false))
                {
                    continue;
                }

                Node<Item> existingNode = MasterNode.GetExistingNode(item, false, false);

                if (existingNode != null)
                {
                    node.AddChild(existingNode, true);
                    MasterNode.Children.Remove(existingNode);
                    continue;
                }

                existingNode = MasterNode.GetExistingNode(item, true, false);

                if (existingNode != null)
                {
                    existingNode = existingNode.GetCopy(true);
                    node.AddChild(existingNode, true);
                    continue;
                }

                existingNode = new Node<Item>(item);
                node.AddChild(existingNode, true);

                GetNodeInformation(existingNode);
            }
        }
    }
}
