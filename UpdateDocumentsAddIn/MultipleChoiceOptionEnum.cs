// <copyright file="MultipleChoiceOptionEnum.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Enumeration for options settings, specifying how they should be handled.
    /// </summary>
    public enum MultipleChoiceOptionEnum
    {
        /// <summary>
        /// No changes should take place.
        /// </summary>
        NoChange,

        /// <summary>
        /// The option should be yes or on.
        /// </summary>
        Yes,

        /// <summary>
        /// The option should be no or off.
        /// </summary>
        No,
    }
}
