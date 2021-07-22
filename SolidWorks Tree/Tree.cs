// <copyright file="Tree.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Text;
using JSR.BaseClassLibrary;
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
            Connector.Load();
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
        public static DocumentManagerConnector Connector { get; set; }

        /// <summary>
        /// Gets a collection of root notes within the tree.
        /// </summary>
        public BaseCollection<Node> Nodes { get; } = new BaseCollection<Node>();
    }
}
