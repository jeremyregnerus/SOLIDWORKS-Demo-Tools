// <copyright file="SettingsMock.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropertyManager.Mocks
{
    /// <summary>
    /// Mock settings for creating WPF.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2227:Collection properties should be read only", Justification = "Swapping out lists for implementation.")]
    public class SettingsMock : ISettings
    {
        /// <inheritdoc/>
        public bool PropertyEditingEnabled { get; set; } = true;

        /// <inheritdoc/>
        public string DefaultUser { get; set; } = "Jeremy Regnerus";

        /// <inheritdoc/>
        public List<string> UserList { get; set; } = new List<string>() { "Jeremy Regnerus", "Mark Schneider", "Mark Peterson", "Michael Steeves" };

        /// <inheritdoc/>
        public string DefaultMaterial { get; set; } = "Aluminum";

        /// <inheritdoc/>
        public List<string> MaterialList { get; set; } = new List<string>() { "Aluminum", "Steel", "Brass" };

        /// <inheritdoc/>
        public string DefaultProcess { get; set; } = "Machined";

        /// <inheritdoc/>
        public List<string> ProcessList { get; set; } = new List<string>() { "Machined", "Laser Cut", "Formed" };

        /// <inheritdoc/>
        public string DefaultFinish { get; set; } = "Polished";

        /// <inheritdoc/>
        public List<string> FinishList { get; set; } = new List<string>() { "Polished", "Annodized", "Painted" };

        /// <inheritdoc/>
        public string DefaultVendor { get; set; } = "SolidWorks";

        /// <inheritdoc/>
        public List<string> VendorList { get; set; } = new List<string>() { "SolidWorks", "Dassault Systems" };

        /// <inheritdoc/>
        public string DefaultStatus { get; set; } = "Released";

        /// <inheritdoc/>
        public List<string> StatusList { get; set; } = new List<string>() { "Design", "Released", "Obsolete" };

        /// <inheritdoc/>
        public string DefaultCustomer { get; set; } = "SolidWorks";

        /// <inheritdoc/>
        public List<string> CustomerList { get; set; } = new List<string>() { "SolidWorks", "Dassauly Systemes" };

        /// <inheritdoc/>
        public bool EditLists { get; set; } = true;

        /// <inheritdoc/>
        public bool LinkMaterial { get; set; } = true;

        /// <inheritdoc/>
        public bool LinkWeight { get; set; } = true;

        /// <inheritdoc/>
        public bool LinkCost { get; set; } = true;

        /// <inheritdoc/>
        public bool GetNumberFromReference { get; set; } = true;

        /// <inheritdoc/>
        public bool GetDescriptionFromReference { get; set; } = true;

        /// <inheritdoc/>
        public bool GetStatusFromReference { get; set; } = true;

        /// <inheritdoc/>
        public bool GetCustomerFromReference { get; set; } = true;

        /// <inheritdoc/>
        public bool GetProjectFromReference { get; set; } = true;

        /// <inheritdoc/>
        public bool GetRevisionFromReference { get; set; } = true;

        /// <inheritdoc/>
        public bool UseConfigurationSpecificProperties { get; set; } = true;

        /// <inheritdoc/>
        public bool SwitchConfigurationsAutomatically { get; set; } = true;

        /// <inheritdoc/>
        public bool DeleteNumberOnNewConfiguration { get; set; } = true;

        /// <inheritdoc/>
        public bool GenerateNumber { get; set; } = true;

        /// <inheritdoc/>
        public bool SetDateCreated { get; set; } = true;

        /// <inheritdoc/>
        public bool ChangeDocumentName { get; set; } = true;

        /// <inheritdoc/>
        public bool RenameDocumentToNumber { get; set; } = true;

        /// <inheritdoc/>
        public bool RenameDocumentToDescription { get; set; } = false;

        /// <inheritdoc/>
        public bool RenameDocumentToNumberDescription { get; set; } = false;

        /// <inheritdoc/>
        public bool EnablePDMProperites { get; set; } = true;
    }
}
