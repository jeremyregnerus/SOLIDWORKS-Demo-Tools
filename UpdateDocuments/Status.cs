// <copyright file="Status.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

namespace UpdateDocuments
{
    /// <summary>
    /// Contains the status of updated components.
    /// </summary>
    public class Status
    {
        /// <summary>
        /// Gets or sets the file location for the part.
        /// </summary>
        public string FilePath { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the document has rebuild errors or warnings.
        /// </summary>
        public bool ErrorsOrWarnings { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the document exists.
        /// </summary>
        public bool Exists { get; set; } = true;

        /// <summary>
        /// Gets or sets a value indicating whether the document has external references.
        /// </summary>
        public bool ExternalReferences { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the document has features with helixes.
        /// </summary>
        public bool Helixes { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the document has multiple configurations.
        /// </summary>
        public bool MultipleConfigurations { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the document is read only.
        /// </summary>
        public bool ReadOnly { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the document is updated.
        /// </summary>
        public bool Updated { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the document if an incompatible type.
        /// </summary>
        public bool Incompatible { get; set; }
    }
}
