// <copyright file="Node.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using JSR.BaseClassLibrary;
using SolidWorks.Interop.swdocumentmgr;

namespace SolidWorksTree
{
    /// <summary>
    /// Represents a Component in a tree structure.
    /// </summary>
    public class Node : BaseClass
    {
        private Item item;

        /// <summary>
        /// Initializes a new instance of the <see cref="Node"/> class.
        /// This constructor should only be used when creating a copy of a Node.
        /// No components will be evaluated with this constructor, it's expected they already exist within the item.
        /// </summary>
        /// <param name="item">Item to add to this node.</param>
        public Node(Item item)
        {
            Item = item;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Node"/> class.
        /// </summary>
        /// <param name="document">Document Manager document to generate nodes.</param>
        public Node(SwDMDocument27 document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }

            Item = new Item(document);
            GetComponents(document);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Node"/> class.
        /// </summary>
        /// <param name="component">Document Manager component to generate tree nodes.</param>
        public Node(SwDMComponent11 component)
        {
            if (component == null)
            {
                throw new ArgumentNullException(nameof(component));
            }

            Item = new Item(component);
            GetComponents((SwDMDocument27)component.GetDocument(true, out SwDmDocumentOpenError _));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Node"/> class.
        /// </summary>
        /// <param name="filePath">Filepath of a SolidWorks document to generate nodes.</param>
        /// <param name="dmApp">Document Manager application.</param>
        public Node(string filePath, SwDMApplication4 dmApp)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                throw new ArgumentNullException(nameof(filePath));
            }

            if (dmApp == null)
            {
                throw new ArgumentNullException(nameof(dmApp));
            }

            Item = new Item(filePath, dmApp, out SwDMDocument27 document);
            GetComponents(document);
        }

        /// <summary>
        /// Gets or sets the Component in this node.
        /// </summary>
        public Item Item
        {
            get => item;
            set => SetValue(value, ref item);
        }

        /// <summary>
        /// Gets the children of this node.
        /// </summary>
        public ObservableCollection<Node> Children { get; } = new ObservableCollection<Node>();

        /// <summary>
        /// Gets or sets the Parent of this node.
        /// </summary>
        public Node Parent { get; set; }

        /// <summary>
        /// Gets the Root Component Node of the structure.
        /// </summary>
        public Node Root { get => Parent is null ? this : Parent.Root; }

        /// <summary>
        /// Check if a component already exists.
        /// </summary>
        /// <param name="filePath">Filepath to search for.</param>
        /// <param name="recursive">Recursively search through the child nodes.</param>
        /// <param name="root">Start search from the root node.</param>
        /// <returns>True if the component already exists.</returns>
        public bool ItemExists(string filePath, bool recursive, bool root)
        {
            if (root)
            {
                return ItemExists(filePath, recursive, false);
            }

            if (Children.Any(x => x.Item.Match(filePath)))
            {
                return true;
            }

            if (recursive)
            {
                foreach (Node node in Children)
                {
                    if (node.ItemExists(filePath, recursive, false))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        /// <summary>
        /// Gets an existing instance of a <see cref="Item"/> if it exists.
        /// </summary>
        /// <param name="filePath">Filepath to search for.</param>
        /// <param name="recursive">Recursively search this node and its children nodes.</param>
        /// <param name="root">Start search from the root node.</param>
        /// <returns>A matching component, or null if none was found.</returns>
        public Item GetExistingItem(string filePath, bool recursive, bool root)
        {
            return GetExistingNode(filePath, recursive, root)?.Item;
        }

        /// <summary>
        /// Get an existing node that contains the same <see cref="SolidWorksTree.Item"/>.
        /// </summary>
        /// <param name="filePath">The filepath the item should represent.</param>
        /// <param name="recursive">Whether to recursively search for the Node from all children.</param>
        /// <param name="root">Whether to start the search at the root Node of this tree.</param>
        /// <returns>A node that has the same filepath as provided. Null if none is found.</returns>
        public Node GetExistingNode(string filePath, bool recursive, bool root = false)
        {
            if (root)
            {
                return Root.GetExistingNode(filePath, recursive, false);
            }

            foreach (Node node in Children)
            {
                if (node.item.Match(filePath))
                {
                    return node;
                }
            }

            if (recursive)
            {
                foreach (Node node in Children)
                {
                    Node child = node.GetExistingNode(filePath, true, false);

                    if (child != null)
                    {
                        return child;
                    }
                }
            }

            return null;
        }

        /// <summary>
        /// Get's a list of all the items contained within this node.
        /// </summary>
        /// <param name="recursive">Whether to recursively get the items from the children of this node.</param>
        /// <param name="root">Whether to start getting the list from the Root node.</param>
        /// <returns>A list of items.</returns>
        public List<Item> GetItems(bool recursive, bool root)
        {
            if (root)
            {
                return Root.GetItems(recursive, false);
            }

            List<Item> items = new List<Item>();

            foreach (Node node in Children)
            {
                items.Add(node.Item);

                if (recursive)
                {
                    foreach (Item component in node.GetItems(true, false))
                    {
                        if (!items.Contains(component) || !items.Exists(c => c.Match(component)))
                        {
                            items.Add(component);
                        }
                    }
                }
            }

            return items;
        }

        /// <summary>
        /// Gets the number of items in the tree.
        /// </summary>
        /// <param name="recursive">Whether to recursively inlude the children of this node in the count.</param>
        /// <param name="root">Whether to start the count from the Root node.</param>
        /// <param name="unique">Whether to only include unique items.</param>
        /// <returns>The number of items.</returns>
        public int GetItemCount(bool recursive, bool root, bool unique)
        {
            if (root)
            {
                Root.GetItemCount(recursive, false, unique);
            }

            if (!recursive)
            {
                return Children.Count;
            }

            if (!unique)
            {
                int i = Children.Count;

                foreach (Node node in Children)
                {
                    i += node.GetItemCount(true, false, false);
                }
            }

            return GetItems(true, false).Count;
        }

        /// <summary>
        /// Gets a copy of this node with a reference to the orginal item.
        /// </summary>
        /// <returns>A copy of this node.</returns>
        public Node GetCopy()
        {
            Node copy = new Node(Item);

            foreach (Node node in Children)
            {
                copy.Children.Add(node.GetCopy(copy));
            }

            return copy;
        }

        /// <summary>
        /// Gets a copy of this node with a reference to the original item.
        /// </summary>
        /// <param name="parent">The new parent for the copied node.</param>
        /// <returns>A copy of this node.</returns>
        public Node GetCopy(Node parent)
        {
            Node copy = GetCopy();
            copy.Parent = parent;
            return copy;
        }

        private void GetComponents(SwDMDocument27 document)
        {
            if (document != null)
            {
                foreach (string configuration in document.ConfigurationManager.GetConfigurationNames())
                {
                    GetComponents((SwDMConfiguration17)document.ConfigurationManager.GetConfigurationByName(configuration));
                }
            }
        }

        private void GetComponents(SwDMConfiguration17 configuration)
        {
            if (configuration != null)
            {
                foreach (SwDMComponent11 component in configuration.GetComponents())
                {
                    if (!ItemExists(component.PathName, false, false))
                    {
                        Node node = GetExistingNode(component.PathName, true, true);

                        if (node != null)
                        {
                            Children.Add(node.GetCopy(this));
                        }
                        else
                        {
                            Children.Add(new Node(component));
                        }
                    }
                }
            }
        }
    }
}
