// <copyright file="Item.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.IO;
using DocumentTypes;
using JSR.BaseClassLibrary;
using SolidWorks.Interop.swdocumentmgr;
using SolidWorksConnectionTools;

namespace SolidWorksTree
{
    /// <summary>
    /// Stores SolidWorks Component information for processing.
    /// </summary>
    public class Item : BaseClass
    {
        private string filePath;
        private bool isToolBox;
        private bool isVirtual;

        /// <summary>
        /// Initializes a new instance of the <see cref="Item"/> class.
        /// </summary>
        /// <param name="filePath">Filepath of the component.</param>
        /// <param name="connector">Document Manager Connector.</param>
        public Item(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                throw new ArgumentNullException(nameof(filePath));
            }

            if (!Tree.Connector.IsLoaded)
            {
                throw new AppDomainUnloadedException("The Document Manager API failed to load.");
            }

            FilePath = filePath;

            if (IsValid)
            {
                GetDocumentInformation(Tree.Connector.GetDocument(filePath));
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Item"/> class.
        /// </summary>
        /// <param name="document">Document Manager document to create the node from.</param>
        public Item(SwDMDocument27 document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }

            FilePath = document.FullName;

            if (IsValid)
            {
                GetDocumentInformation(document);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Item"/> class.
        /// </summary>
        /// <param name="component">SolidWorks Component to create from.</param>
        public Item(SwDMComponent11 component)
        {
            if (component == null)
            {
                throw new ArgumentNullException(nameof(component));
            }

            FilePath = component.PathName;
            IsVirtual = component.IsVirtual;

            if (IsValid)
            {
                GetDocumentInformation((SwDMDocument27)component.GetDocument(true, out SwDmDocumentOpenError _));
            }
        }

        /// <summary>
        /// Gets a list of component references in this document.
        /// </summary>
        public List<string> Components { get; } = new List<string>();

        /// <summary>
        /// Gets the document type.
        /// </summary>
        public SwDmDocumentType DocumentType { get => SolidWorksDocumentTypes.GetDocumentManagerDocumentType(FilePath); }

        /// <summary>
        /// Gets a value indicating whether the component's file exists.
        /// </summary>
        public bool Exists { get => File.Exists(filePath); }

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
        /// Gets a value indicating whether the component is an assembly.
        /// </summary>
        public bool IsAssembly { get => DocumentType == SwDmDocumentType.swDmDocumentAssembly; }

        /// <summary>
        /// Gets a value indicating whether the component is a part.
        /// </summary>
        public bool IsPart { get => DocumentType == SwDmDocumentType.swDmDocumentPart; }

        /// <summary>
        /// Gets a value indicating whether the component is ReadOnly.
        /// </summary>
        public bool IsReadOnly { get => new FileInfo(FilePath).IsReadOnly; }

        /// <summary>
        /// Gets a value indicating whether the component is a Toolbox component.
        /// </summary>
        public bool IsToolbox { get => isToolBox; private set => SetValue(value, ref isToolBox); }

        /// <summary>
        /// Gets a value indicating whether this component exists and is a SolidWorks Assembly or Part document.
        /// </summary>
        public bool IsValid { get => Exists && (IsAssembly || IsPart); }

        /// <summary>
        /// Gets a value indicating whether this component is virtual.
        /// </summary>
        public bool IsVirtual { get => isVirtual; private set => SetValue(value, ref isVirtual); }

        /// <summary>
        /// Gets a list of all the references in this document.
        /// </summary>
        public List<string> References { get; } = new List<string>();

        /// <summary>
        /// Gets or the component's title.
        /// </summary>
        public string Title { get => Path.GetFileNameWithoutExtension(filePath); }

        /// <summary>
        /// Gets a list of all the file locations where this document is referenced.
        /// </summary>
        public List<string> WhereUsed { get; } = new List<string>();

        /// <inheritdoc/>
        public override bool Equals(object obj)
        {
            if (obj == null)
            {
                return false;
            }

            if (obj == this)
            {
                return true;
            }

            if (GetType() == obj.GetType() || obj.GetType() == typeof(string))
            {
                return ToString().Equals(obj.ToString(), StringComparison.OrdinalIgnoreCase);
            }

            return false;
        }

        /// <inheritdoc/>
        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }

        /// <inheritdoc/>
        public override string ToString()
        {
            return filePath;
        }

        private void GetDocumentInformation(SwDMDocument27 document)
        {
            if (document != null)
            {
                IsToolbox = document.ToolboxPart != SwDmToolboxPartType.swDmNotAToolboxPart;

                foreach (string configurationName in document.ConfigurationManager.GetConfigurationNames())
                {
                    SwDMSearchOption searchOption = Tree.Connector.DmApp.GetSearchOptionObject();
                    searchOption.SearchFilters = (int)SwDmSearchFilters.SwDmSearchExternalReference + 1;

                    string[] externalReferences = document.GetAllExternalReferences5(searchOption, out object brokenReferences, out object virtualReferences, out _, out _);

                    foreach (string filePath in externalReferences)
                    {
                        if (!References.Contains(filePath))
                        {
                            References.Add(filePath);
                        }
                    }

                    searchOption.SearchFilters = (int)SwDmSearchFilters.SwDmSearchExternalReference;

                    externalReferences = document.GetAllExternalReferences5(searchOption, out brokenReferences, out virtualReferences, out _, out _);

                    foreach (string filePath in externalReferences)
                    {
                        if (!Components.Contains(filePath))
                        {
                            Components.Add(filePath);
                        }
                    }

                    if (SolidWorksDocumentTypes.GetDocumentManagerDocumentType(document.FullName) == SwDmDocumentType.swDmDocumentAssembly)
                    {
                        SwDMConfiguration17 configuration = (SwDMConfiguration17)document.ConfigurationManager.GetConfigurationByName(document.ConfigurationManager.GetActiveConfigurationName());

                        foreach (SwDMComponent11 component in configuration.GetComponents())
                        {
                            if (!Components.Contains(component.PathName))
                            {
                                Components.Add(component.PathName);
                            }
                        }
                    }
                }
            }
        }
    }
}
