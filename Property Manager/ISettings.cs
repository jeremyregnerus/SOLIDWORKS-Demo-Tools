// <copyright file="ISettings.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using System.Windows.Documents;

namespace PropertyManager
{
    /// <summary>
    /// Interface for the settings used in this application.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2227:Collection properties should be read only", Justification = "Changing lists")]
    public interface ISettings
    {
        /// <summary>
        /// Gets or sets a value indicating whether property management is active.
        /// </summary>
        bool PropertyEditingEnabled { get; set; }

        /// <summary>
        /// Gets or sets the default user.
        /// </summary>
        string DefaultUser { get; set; }

        /// <summary>
        /// Gets or sets the list of users.
        /// </summary>
        List<string> UserList { get; set; }

        /// <summary>
        /// Gets or sets the default material.
        /// </summary>
        string DefaultMaterial { get; set; }

        /// <summary>
        /// Gets or sets the list of materials.
        /// </summary>
        List<string> MaterialList { get; set; }

        /// <summary>
        /// Gets or sets the default process.
        /// </summary>
        string DefaultProcess { get; set; }

        /// <summary>
        /// Gets or sets the list of processes.
        /// </summary>
        List<string> ProcessList { get; set; }

        /// <summary>
        /// Gets or sets the default finish.
        /// </summary>
        string DefaultFinish { get; set; }

        /// <summary>
        /// Gets or sets the list of finishes.
        /// </summary>
        List<string> FinishList { get; set; }

        /// <summary>
        /// Gets or sets the default vendor.
        /// </summary>
        string DefaultVendor { get; set; }

        /// <summary>
        /// Gets or sets the list of vendors.
        /// </summary>
        List<string> VendorList { get; set; }

        /// <summary>
        /// Gets or sets the default status.
        /// </summary>
        string DefaultStatus { get; set; }

        /// <summary>
        /// Gets or sets the list of status.
        /// </summary>
        List<string> StatusList { get; set; }

        /// <summary>
        /// Gets or sets the default customer.
        /// </summary>
        string DefaultCustomer { get; set; }

        /// <summary>
        /// Gets or sets the list of customers.
        /// </summary>
        List<string> CustomerList { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether lists can be edited.
        /// </summary>
        bool EditLists { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the material value should be linked.
        /// </summary>
        bool LinkMaterial { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the weight value should be linked.
        /// </summary>
        bool LinkWeight { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the cost value should be linked.
        /// </summary>
        bool LinkCost { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether a drawing should copy the number value from its referenced component.
        /// </summary>
        bool GetNumberFromReference { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether a drawing should copy the description value from its referenced component.
        /// </summary>
        bool GetDescriptionFromReference { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether a drawing should copy the status value from its referenced component.
        /// </summary>
        bool GetStatusFromReference { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether a drawing should copy the customer value from its referenced component.
        /// </summary>
        bool GetCustomerFromReference { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether a drawing should copy the project value from its referenced component.
        /// </summary>
        bool GetProjectFromReference { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether a drawing should copy the revision value from its referenced component.
        /// </summary>
        bool GetRevisionFromReference { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether properties should be created and edited as configuration specific.
        /// </summary>
        bool UseConfigurationSpecificProperties { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether configurations should automatically switch when a different configuration is selected.
        /// </summary>
        bool SwitchConfigurationsAutomatically { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the number property should be cleared in a configuration when a new configuration is created.
        /// </summary>
        bool DeleteNumberOnNewConfiguration { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the number property should be generated automatically.
        /// </summary>
        bool GenerateNumber { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the date created property should be automatically set.
        /// </summary>
        bool SetDateCreated { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the document's name is changed automatically.
        /// </summary>
        bool ChangeDocumentName { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to rename the document to the number value.
        /// </summary>
        bool RenameDocumentToNumber { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to rename the document to the description value.
        /// </summary>
        bool RenameDocumentToDescription { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether to rename the dicument to the number and description value.
        /// </summary>
        bool RenameDocumentToNumberDescription { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether SOLIDWORKS PDM properties are disabled.
        /// </summary>
        bool EnablePDMProperites { get; set; }
    }
}