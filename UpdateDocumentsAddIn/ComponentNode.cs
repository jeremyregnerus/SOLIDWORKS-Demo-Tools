// <copyright file="ComponentNode.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using JSR.BaseClassLibrary;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Represents a Component in a tree structure.
    /// </summary>
    public class ComponentNode : BaseClass
    {
        /// <summary>
        /// Gets or sets the Component wrapped by this object.
        /// </summary>
        public Component Component { get; set; }

        /// <summary>
        /// Gets the children of this node.
        /// </summary>
        public ObservableCollection<ComponentNode> Children { get; } = new ObservableCollection<ComponentNode>();

        /// <summary>
        /// Gets or sets the Parent of this node.
        /// </summary>
        public ComponentNode ParentNode { get; set; }

        /// <summary>
        /// Gets the Root Component Node of the structure.
        /// </summary>
        public ComponentNode RootNode { get => ParentNode is null ? this : ParentNode.RootNode; }

        public void AddChild(ComponentNode componentNode)
        {
            throw new NotImplementedException();
        }
    }
}
