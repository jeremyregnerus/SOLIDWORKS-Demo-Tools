// <copyright file="Component.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using DocumentTypes;
using JSR.BaseClassLibrary;
using SolidWorks.Interop.swdocumentmgr;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Stores SolidWorks Component information for processing.
    /// </summary>
    public class Component : BaseClass
    {
        private string filePath;
        private bool isUpdated;
        private bool isToolBox;

        /// <summary>
        /// Initializes a new instance of the <see cref="Component"/> class.
        /// </summary>
        /// <param name="filePath">Filepath of the component.</param>
        /// <param name="dmApp">Document Manager Application.</param>
        public Component(string filePath, SwDMApplication4 dmApp)
        {
            FilePath = filePath;

            if (Exists)
            {
                PopulateDocument((SwDMDocument27)dmApp.GetDocument(filePath, DocumentType, true, out SwDmDocumentOpenError _));
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Component"/> class.
        /// </summary>
        /// <param name="document">Document manager document.</param>
        public Component(SwDMDocument27 document)
        {
            FilePath = document.FullName;
            PopulateDocument(document);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Component"/> class.
        /// </summary>
        /// <param name="component">SolidWorks Component to create from.</param>
        public Component(SwDMComponent11 component)
        {
            FilePath = component.PathName;

            if (Exists)
            {
                PopulateDocument((SwDMDocument27)component.GetDocument(true, out SwDmDocumentOpenError _));
            }
        }

        /// <summary>
        /// Gets or the component's title.
        /// </summary>
        public string Title { get => Path.GetFileNameWithoutExtension(filePath); }

        /// <summary>
        /// Gets the file location of the component.
        /// </summary>
        public string FilePath
        {
            get => filePath;
            private set
            {
                if (SetValue(value, ref filePath))
                {
                    NotifyPropertyChanged(nameof(Title));
                    NotifyPropertyChanged(nameof(DocumentType));
                    NotifyPropertyChanged(nameof(Exists));
                    NotifyPropertyChanged(nameof(IsReadOnly));
                }
            }
        }

        /// <summary>
        /// Gets the document type.
        /// </summary>
        public SwDmDocumentType DocumentType { get => SolidWorksDocumentTypes.GetDocumentManagerDocumentType(FilePath); }

        /// <summary>
        /// Gets a value indicating whether the component's file exists.
        /// </summary>
        public bool Exists { get => File.Exists(filePath); }

        /// <summary>
        /// Gets a value indicating whether the component is a Toolbox component.
        /// </summary>
        public bool IsToolbox { get => isToolBox; private set => SetValue(value, ref isToolBox); }

        /// <summary>
        /// Gets a value indicating whether the component is ReadOnly.
        /// </summary>
        public bool IsReadOnly { get => new FileInfo(FilePath).IsReadOnly; }

        /// <summary>
        /// Gets a value indicating whether the document is updated.
        /// </summary>
        public bool IsUpdated { get => isUpdated; private set => SetValue(value, ref isUpdated); }

        /// <summary>
        /// Gets the document's children.
        /// </summary>
        public ObservableCollection<Component> Components { get; } = new ObservableCollection<Component>();

        /// <summary>
        /// Gets the documents external references.
        /// </summary>
        public ObservableCollection<Component> ExternalReferences { get; } = new ObservableCollection<Component>();

        private void PopulateDocument(SwDMDocument27 document)
        {
            if (document != null)
            {
                IsToolbox = document.ToolboxPart != SwDmToolboxPartType.swDmNotAToolboxPart;

                foreach (string configurationName in document.ConfigurationManager.GetConfigurationNames())
                {
                    PopulateComponents((SwDMConfiguration17)document.ConfigurationManager.GetConfigurationByName(configurationName));
                }
            }
        }

        private void PopulateComponents(SwDMConfiguration17 configuration)
        {
            if (configuration != null)
            {
                foreach (SwDMComponent11 component in configuration.GetComponents())
                {
                    if (!Components.Any(c => c.FilePath.Equals(component.PathName, StringComparison.OrdinalIgnoreCase)))
                    {
                        Components.Add(new Component(component));
                    }
                }
            }
        }
    }
}
