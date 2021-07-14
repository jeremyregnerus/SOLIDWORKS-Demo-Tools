// <copyright file="Component.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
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
        private bool isToolBox;
        private bool isUpdated;

        /// <summary>
        /// Initializes a new instance of the <see cref="Component"/> class.
        /// </summary>
        /// <param name="filePath">Filepath of the component.</param>
        /// <param name="dmApp">Document Manager Application.</param>
        public Component(string filePath, SwDMApplication4 dmApp)
        {
            FilePath = filePath;

            if (IsValid)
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

            if (IsValid)
            {
                PopulateDocument(document);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Component"/> class.
        /// </summary>
        /// <param name="component">SolidWorks Component to create from.</param>
        public Component(SwDMComponent11 component)
        {
            FilePath = component.PathName;

            if (IsValid)
            {
                PopulateDocument((SwDMDocument27)component.GetDocument(true, out SwDmDocumentOpenError _));
            }
        }

        /// <summary>
        /// Gets the document's children.
        /// </summary>
        public List<Component> Components { get; } = new List<Component>();

        /// <summary>
        /// Gets the document type.
        /// </summary>
        public SwDmDocumentType DocumentType { get => SolidWorksDocumentTypes.GetDocumentManagerDocumentType(FilePath); }

        /// <summary>
        /// Gets a value indicating whether the component's file exists.
        /// </summary>
        public bool Exists { get => File.Exists(filePath); }

        /// <summary>
        /// Gets the documents external references.
        /// </summary>
        public List<Component> ExternalReferences { get; } = new List<Component>();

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
        /// Gets a value indicating whether the component is ReadOnly.
        /// </summary>
        public bool IsReadOnly { get => new FileInfo(FilePath).IsReadOnly; }

        /// <summary>
        /// Gets a value indicating whether the component is a Toolbox component.
        /// </summary>
        public bool IsToolbox { get => isToolBox; private set => SetValue(value, ref isToolBox); }

        /// <summary>
        /// Gets a value indicating whether the document is updated.
        /// </summary>
        public bool IsUpdated { get => isUpdated; private set => SetValue(value, ref isUpdated); }

        /// <summary>
        /// Gets a value indicating whether this component exists and is a SolidWorks Assembly or Part document.
        /// </summary>
        public bool IsValid { get => Exists && (DocumentType == SwDmDocumentType.swDmDocumentAssembly || DocumentType == SwDmDocumentType.swDmDocumentPart); }

        /// <summary>
        /// Gets or the component's title.
        /// </summary>
        public string Title { get => Path.GetFileNameWithoutExtension(filePath); }

        /// <summary>
        /// Gets a list of all the places this component is used.
        /// </summary>
        public List<Component> WhereUsed { get; } = new List<Component>();

        /// <summary>
        /// Adds a component to the Components list.
        /// </summary>
        /// <param name="filePath">Filepath to add.</param>
        /// <param name="dmApp">Document Manager application.</param>
        public void AddComponent(string filePath, SwDMApplication4 dmApp)
        {
            if (!ComponentsContains(filePath))
            {
                Components.Add(new Component(filePath, dmApp));
            }
        }

        /// <summary>
        /// Adds a component to the Components list.
        /// </summary>
        /// <param name="component">Component to add.</param>
        public void AddComponent(Component component)
        {
            if (!ComponentsContains(component.FilePath))
            {
                Components.Add(component);
            }
        }

        /// <summary>
        /// Adds a SolidWorks component to the Components list.
        /// </summary>
        /// <param name="component">SolidWorks Component to add.</param>
        public void AddComponent(SwDMComponent11 component)
        {
            if (!ComponentsContains(component.PathName))
            {
                Components.Add(new Component(component));
            }
        }

        /// <summary>
        /// Checks if a given filepath already exists within the Components list.
        /// </summary>
        /// <param name="filePath">Filepath to evaluate.</param>
        /// <returns>True if the filepath already exists, otherwise false.</returns>
        public bool ComponentsContains(string filePath)
        {
            return Contains(filePath, Components);
        }

        /// <summary>
        /// Gets whether any of the lists on this component contain a given filepath.
        /// </summary>
        /// <param name="filePath">Filepath to search for.</param>
        /// <returns>True if the filepath exists in one of the lists, otherwise false.</returns>
        public bool Contains(string filePath)
        {
            return ComponentsContains(filePath) || ExternalReferencesContains(filePath) || WhereUsedContains(filePath);
        }

        /// <summary>
        /// Checks if a given filepath already exists within the External Refernces list.
        /// </summary>
        /// <param name="filePath">Filepath to check.</param>
        /// <returns>True if the filepath already exists, otherwise false.</returns>
        public bool ExternalReferencesContains(string filePath)
        {
            return Contains(filePath, ExternalReferences);
        }

        /// <summary>
        /// Checks if a given filepath already exists within the WhereUsed list.
        /// </summary>
        /// <param name="filePath">Filepath to check.</param>
        /// <returns>True if the filepath already exists, otherwise false.</returns>
        public bool WhereUsedContains(string filePath)
        {
            return Contains(filePath, WhereUsed);
        }

        private static bool Contains(string filePath, IEnumerable<Component> list)
        {
            return list.Any(component => component.FilePath.Equals(filePath, StringComparison.OrdinalIgnoreCase));
        }

        private void PopulateComponents(SwDMConfiguration17 configuration)
        {
            if (configuration != null)
            {
                foreach (SwDMComponent11 component in configuration.GetComponents())
                {
                    AddComponent(component);
                }
            }
        }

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
    }
}
