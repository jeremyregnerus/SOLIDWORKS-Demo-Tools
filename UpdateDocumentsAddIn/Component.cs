// <copyright file="Component.cs" company="Dassault Systemes, SOLIDWORKS">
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
    /// Stores SolidWorks Component information for processing.
    /// </summary>
    public class Component : BaseClass
    {
        private string title;
        private string activeConfiguration;
        private string filePath;
        private string documentType;
        private bool isToolbox;
        private bool isSuppressed;
        private bool isSpeedPak;
        private bool isReadOnly;

        /// <summary>
        /// Gets or sets the component's title.
        /// </summary>
        public string Title { get => title; set => SetValue(value, ref title); }

        /// <summary>
        /// Gets or sets the file location of the component.
        /// </summary>
        public string FilePath { get => filePath; set => SetValue(value, ref filePath); }

        /// <summary>
        /// Gets or sets the name of the configuration being referenced.
        /// </summary>
        public string ActiveConfiguration { get => activeConfiguration; set => SetValue(value, ref activeConfiguration); }

        /// <summary>
        /// Gets a list of the configuration names in the document.
        /// </summary>
        public ObservableCollection<string> Configurations { get; } = new ObservableCollection<string>();

        /// <summary>
        /// Gets or sets the document type.
        /// </summary>
        public string DocumentType { get => documentType; set => SetValue(value, ref documentType); }

        /// <summary>
        /// Gets or sets a value indicating whether the component is a Toolbox component.
        /// </summary>
        public bool IsToolbox { get => isToolbox; set => SetValue(value, ref isToolbox); }

        /// <summary>
        /// Gets or sets a value indicating whether the component is Suppressed.
        /// </summary>
        public bool IsSuppressed { get => isSuppressed; set => SetValue(value, ref isSuppressed); }

        /// <summary>
        /// Gets or sets a value indicating whether the component is a SpeedPak.
        /// </summary>
        public bool IsSpeedPak { get => isSpeedPak; set => SetValue(value, ref isSpeedPak); }

        /// <summary>
        /// Gets or sets a value indicating whether the component is ReadOnly.
        /// </summary>
        public bool IsReadOnly { get => isReadOnly; set => SetValue(value, ref isReadOnly); }

        /// <summary>
        /// Gets the document's children.
        /// </summary>
        public ObservableCollection<Component> Children { get; } = new ObservableCollection<Component>();

        /// <summary>
        /// Gets the number of decendant components from this component.
        /// </summary>
        public int ComponentCount => Children.Count + Children.Sum(c => c.ComponentCount);
    }
}
