// <copyright file="Item.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.IO;
using DocumentTypes;
using JSR.BaseClassLibrary;
using SolidWorks.Interop.swdocumentmgr;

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
        /// <param name="dmApp">Document Manager Application.</param>
        /// <param name="document">Document Manager Document that is created during the creation of this object.</param>
        public Item(string filePath, SwDMApplication4 dmApp, out SwDMDocument27 document)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                throw new ArgumentNullException(nameof(filePath));
            }

            if (dmApp == null)
            {
                throw new ArgumentNullException(nameof(dmApp));
            }

            FilePath = filePath;

            if (IsValid)
            {
                document = (SwDMDocument27)dmApp.GetDocument(filePath, DocumentType, true, out SwDmDocumentOpenError _);
                SetToolBox(document);
            }
            else
            {
                document = null;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Item"/> class.
        /// </summary>
        /// <param name="document">Document manager document.</param>
        public Item(SwDMDocument27 document)
        {
            if (document == null)
            {
                throw new ArgumentNullException(nameof(document));
            }

            FilePath = document.FullName;

            if (IsValid)
            {
                SetToolBox(document);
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
                SetToolBox((SwDMDocument27)component.GetDocument(true, out SwDmDocumentOpenError _));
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
        /// Gets or the component's title.
        /// </summary>
        public string Title { get => Path.GetFileNameWithoutExtension(filePath); }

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

        private void SetToolBox(SwDMDocument27 document)
        {
            if (document != null)
            {
                IsToolbox = document.ToolboxPart != SwDmToolboxPartType.swDmNotAToolboxPart;
            }
        }
    }
}
