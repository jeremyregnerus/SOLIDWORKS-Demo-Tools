// <copyright file="Node.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Linq;
using JSR.BaseClassLibrary;
using SolidWorks.Interop.swdocumentmgr;
using SolidWorksConnectionTools;

namespace SolidWorksTree
{
    /// <summary>
    /// Represents a Component in a tree structure.
    /// </summary>
    public class Node : BaseClass
    {
        private Item item;
        private bool isCopy;
        private Node parent;

        /// <summary>
        /// Initializes a new instance of the <see cref="Node"/> class.
        /// This constructor should only be used when creating a copy of a Node.
        /// No components will be evaluated with this constructor, it's expected they already exist within the item.
        /// </summary>
        /// <param name="item">Item to add to this node.</param>
        /// <param name="parent">The parent of this node.</param>
        public Node(Item item, Node parent)
        {
            Parent = parent;
            Item = item;
        }

        /// <summary>
        /// Gets a list of child Nodes within this Node.
        /// </summary>
        public BaseCollection<Node> Children { get; } = new BaseCollection<Node>();

        /// <summary>
        /// Gets a value indicating whether this is a root Node.
        /// </summary>
        public bool IsRoot { get => Parent == null; }

        /// <summary>
        /// Gets or sets the Item managed by this Node.
        /// </summary>
        public Item Item { get => item; set => SetValue(value, ref item); }

        /// <summary>
        /// Gets or sets the Parent to this Node.
        /// </summary>
        public Node Parent { get => parent; set => SetValue(value, ref parent); }

        /// <summary>
        /// Gets a value indicating whether this Node has Child components.
        /// </summary>
        public bool HasChildren { get => Children.Count > 0; }

        /// <summary>
        /// Gets or sets a value indicating whether this node is a copy.
        /// </summary>
        public bool IsCopy { get => isCopy; set => SetValue(value, ref isCopy); }

        /// <summary>
        /// Gets the Root node for the tree that this Node is contained within.
        /// </summary>
        public Node Root { get => Parent == null ? this : Parent.Root; }

        /// <summary>
        /// Adds a new child Node with an Item to the Children collection.
        /// </summary>
        /// <param name="item">The Item object within the new Child Node.</param>
        /// <param name="unique">Only add items if they do not exist in the list already.</param>
        public void AddChild(Item item, bool unique)
        {
            AddChild(new Node(item, this), unique);
        }

        /// <summary>
        /// Add a Child Node to the Children collection.
        /// </summary>
        /// <param name="node">Child Node to add to the Children collection.</param>
        /// <param name="unique">Only add if the item does not exist in the list already.</param>
        public void AddChild(Node node, bool unique)
        {
            if (unique && ItemExists(node.Item, false, false))
            {
                return;
            }

            node.Parent = this;
            Children.Add(node);
        }

        /// <summary>
        /// Add multiple items to the Children collection.
        /// </summary>
        /// <param name="items">Items to add.</param>
        /// <param name="unique">Only add items if they do not exist in the list already.</param>
        public void AddRange(IEnumerable<Item> items, bool unique)
        {
            foreach (Item item in items)
            {
                AddChild(item, unique);
            }
        }

        /// <summary>
        /// Add multiple nodes to the Children collection.
        /// </summary>
        /// <param name="nodes">Nodes to add.</param>
        /// <param name="unique">Only add items if they do not exist in the list already.</param>
        public void AddRange(IEnumerable<Node> nodes, bool unique)
        {
            foreach (Node node in nodes)
            {
                AddChild(node, unique);
            }
        }

        /// <summary>
        /// Get the Create the Child Nodes for this Node.
        /// </summary>
        public void GetComponents()
        {
            // TODO: verify if Item.IsVirtual is a necessary check or does .IsValue solve this
            if (Item.IsValid && Item.IsAssembly && !Item.IsToolbox)
            {
                
            }
        }

        /// <summary>
        /// Get the Create the Child Nodes for this Node.
        /// </summary>
        /// <param name="document">Document Manager document to process.</param>
        public void GetComponents(SwDMDocument27 document)
        {
            if (document == null)
            {
                return;
            }

            if (Item.IsAssembly)
            {
                SwDMConfiguration17 configuration = (SwDMConfiguration17)document.ConfigurationManager.GetConfigurationByName(document.ConfigurationManager.GetActiveConfigurationName());

                if (configuration == null)
                {
                    return;
                }

                if (configuration.IsSpeedPak())
                {
                    configuration = (SwDMConfiguration17)document.ConfigurationManager.GetConfigurationByName(configuration.GetParentConfigurationName());
                }

                GetComponents(configuration);
            }
        }

        /// <summary>
        /// Get the Create the Child Nodes for this Node.
        /// </summary>
        /// <param name="configuration">Document Manager configuration to process.</param>
        public void GetComponents(SwDMConfiguration17 configuration)
        {
            if (configuration == null)
            {
                return;
            }

            object[] components = configuration.GetComponents();

            if (components == null)
            {
                return;
            }

            foreach (SwDMComponent11 component in components)
            {
                if (!ItemExists(component.PathName, false, false))
                {
                    Node node = GetExistingNode(component.PathName, true, true);

                    if (node != null)
                    {
                        Children.Add(node.GetCopy(this, true));
                    }
                    else
                    {
                        Children.Add(new Node(new Item(component), this));
                    }
                }
            }
        }

        /// <summary>
        /// Gets a new copy of this node.
        /// </summary>
        /// <param name="newParent">The new parent to assign to the copy.</param>
        /// <param name="withChildren">Whether the node should come with copies of its children.</param>
        /// <returns>A copy of this node.</returns>
        public Node GetCopy(Node newParent, bool withChildren)
        {
            Node copy = new Node(Item, newParent) { IsCopy = true };

            if (withChildren)
            {
                foreach (Node node in Children)
                {
                    copy.AddChild(node.GetCopy(copy, withChildren), false);
                }
            }

            return copy;
        }

        /// <summary>
        /// Get the number of children.
        /// </summary>
        /// <param name="recursive">Include all ancestors.</param>
        /// <param name="unique">Only get the number of unique Items.</param>
        /// <param name="fromRoot">Get the value from the Root Node.</param>
        /// <returns>Number of children.</returns>
        public int GetCount(bool recursive, bool unique, bool fromRoot)
        {
            if (fromRoot)
            {
                return Root.GetCount(recursive, unique, false);
            }

            if (!unique)
            {
                int i = Children.Count;

                if (recursive)
                {
                    foreach (Node node in Children)
                    {
                        i += node.GetCount(recursive, unique, false);
                    }
                }

                return i;
            }

            return GetItems(recursive, unique, false).Count;
        }

        /// <summary>
        /// Gets an existing instance of a <see cref="Item"/> if it exists.
        /// </summary>
        /// <param name="item">Item to search for.</param>
        /// <param name="recursive">Recursively search this node and its children nodes.</param>
        /// <param name="fromRoot">Start search from the root node.</param>
        /// <returns>A matching component, or null if none was found.</returns>
        public Item GetExistingItem(Item item, bool recursive, bool fromRoot)
        {
            return GetExistingItem(item.FilePath, recursive, fromRoot);
        }

        /// <summary>
        /// Gets an existing instance of a <see cref="Item"/> if it exists.
        /// </summary>
        /// <param name="filePath">Filepath to search for.</param>
        /// <param name="recursive">Recursively search this node and its children nodes.</param>
        /// <param name="fromRoot">Start search from the root node.</param>
        /// <returns>A matching component, or null if none was found.</returns>
        public Item GetExistingItem(string filePath, bool recursive, bool fromRoot)
        {
            return GetExistingNode(filePath, recursive, fromRoot)?.Item;
        }

        /// <summary>
        /// Get an existing node that contains the same <see cref="Item"/>.
        /// </summary>
        /// <param name="node">An existing node to compare.</param>
        /// <param name="recursive">Whether to recursively search for the Node from all children.</param>
        /// <param name="fromRoot">Whether to start the search at the root Node of this tree.</param>
        /// <returns>A node that has the same filepath as provided. Null if none is found.</returns>
        public Node GetExistingNode(Node node, bool recursive, bool fromRoot)
        {
            return GetExistingNode(node.Item.FilePath, recursive, fromRoot);
        }

        /// <summary>
        /// Get an existing node that contains the same <see cref="Item"/>.
        /// </summary>
        /// <param name="filePath">The filepath the item should represent.</param>
        /// <param name="recursive">Whether to recursively search for the Node from all children.</param>
        /// <param name="fromRoot">Whether to start the search at the root Node of this tree.</param>
        /// <returns>A node that has the same filepath as provided. Null if none is found.</returns>
        public Node GetExistingNode(string filePath, bool recursive, bool fromRoot)
        {
            if (fromRoot)
            {
                return Root.GetExistingNode(filePath, recursive, false);
            }

            foreach (Node node in Children)
            {
                if (node.Item.FilePath.Equals(filePath, StringComparison.OrdinalIgnoreCase))
                {
                    return node;
                }
            }

            if (recursive)
            {
                foreach (Node node in Children)
                {
                    Node existingNode = node.GetExistingNode(filePath, true, false);

                    if (existingNode != null)
                    {
                        return existingNode;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Get a list of the Items in this Node.
        /// </summary>
        /// <param name="recursive">Get all ancestor items.</param>
        /// <param name="unique">Only get one instance of each item.</param>
        /// <param name="fromRoot">Get items from the Root of this Node's tree.</param>
        /// <returns>A list of Items in the Node.</returns>
        public List<Item> GetItems(bool recursive, bool unique, bool fromRoot)
        {
            if (fromRoot)
            {
                return Root.GetItems(recursive, unique, false);
            }

            List<Item> items = new List<Item>();

            foreach (Node node in Children)
            {
                if (unique)
                {
                    if (items.Contains(node.Item))
                    {
                        continue;
                    }

                    items.Add(node.Item);

                    if (recursive)
                    {
                        foreach (Item item in node.GetItems(recursive, unique, false))
                        {
                            if (!items.Contains(item))
                            {
                                items.Add(item);
                            }
                        }
                    }
                }
                else
                {
                    items.Add(node.Item);

                    if (recursive)
                    {
                        items.AddRange(node.GetItems(recursive, unique, false));
                    }
                }
            }

            return items;
        }

        /// <summary>
        /// Checks if the items already exists within the tree.
        /// </summary>
        /// <param name="item">Item to evaluate.</param>
        /// <param name="recursive">Check all ancestors.</param>
        /// <param name="fromRoot">Start from the Root Node.</param>
        /// <returns>True if the item exists.</returns>
        public bool ItemExists(Item item, bool recursive, bool fromRoot)
        {
            return ItemExists(item.FilePath, recursive, fromRoot);
        }

        /// <summary>
        /// Check if a component already exists.
        /// </summary>
        /// <param name="filePath">Filepath to search for.</param>
        /// <param name="recursive">Recursively search through the child nodes.</param>
        /// <param name="fromRoot">Start search from the root node.</param>
        /// <returns>True if the component already exists.</returns>
        public bool ItemExists(string filePath, bool recursive, bool fromRoot)
        {
            if (fromRoot)
            {
                return Root.ItemExists(filePath, recursive, false);
            }

            if (Children.Any(x => x.Item.FilePath.Equals(filePath, StringComparison.OrdinalIgnoreCase)))
            {
                return true;
            }

            if (recursive)
            {
                return Children.Any(node => node.ItemExists(filePath, true, false));
            }

            return false;
        }

        /// <inheritdoc/>
        public override string ToString()
        {
            return Item.FilePath;
        }
    }
}
