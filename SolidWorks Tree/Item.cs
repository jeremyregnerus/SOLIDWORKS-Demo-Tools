// <copyright file="Item.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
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
        public Item(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
            {
                throw new ArgumentNullException(nameof(filePath));
            }

            FilePath = filePath;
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
                    NotifyPropertiesChanged(new List<string>() {
                        nameof(FileName),
                        nameof(Title),
                        nameof(DocumentType),
                        nameof(IsAssembly),
                        nameof(IsDrawing),
                        nameof(IsPart),
                        nameof(Exists),
                        nameof(IsReadOnly), });
                }
            }
        }

        /// <summary>
        /// Gets the name of the file, including extension.
        /// </summary>
        public string FileName { get => Path.GetFileName(filePath); }

        /// <summary>
        /// Gets a value indicating whether the document is an assembly.
        /// </summary>
        public bool IsAssembly { get => DocumentType == SwDmDocumentType.swDmDocumentAssembly; }

        /// <summary>
        /// Gets a value indicating whether the document is a drawing.
        /// </summary>
        public bool IsDrawing { get => DocumentType == SwDmDocumentType.swDmDocumentDrawing; }

        /// <summary>
        /// Gets a value indicating whether the document is a part.
        /// </summary>
        public bool IsPart { get => DocumentType == SwDmDocumentType.swDmDocumentPart; }

        /// <summary>
        /// Gets a value indicating whether the component is ReadOnly.
        /// </summary>
        public bool IsReadOnly { get => new FileInfo(FilePath).IsReadOnly; }

        /// <summary>
        /// Gets or sets a value indicating whether the component is a Toolbox component.
        /// </summary>
        public bool IsToolbox { get => isToolBox; set => SetValue(value, ref isToolBox); }

        /// <summary>
        /// Gets or sets a value indicating whether this component is virtual.
        /// </summary>
        public bool IsVirtual { get => isVirtual; set => SetValue(value, ref isVirtual); }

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
                if (ToString().Equals(obj.ToString(), StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }

                return false;

                // return ToString().Equals(obj.ToString(), StringComparison.OrdinalIgnoreCase);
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
    }
}
