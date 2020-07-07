// <copyright file="IApplicationConnector.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

namespace SolidWorksConnectionTools
{
    /// <summary>
    /// Interface for SOLIDWORKS Addins.
    /// </summary>
    public interface IApplicationConnector
    {
        /// <summary>
        /// Gets a value indicating whether gets whether the addin is loaded or not.
        /// </summary>
        bool IsLoaded { get; }

        /// <summary>
        /// Gets a value for the version of the addin.
        /// </summary>
        int Version { get; }

        /// <summary>
        /// Load the addin.
        /// </summary>
        /// <returns>Returns a value indicating if the addin as loaded or not.</returns>
        bool Load();
    }
}
