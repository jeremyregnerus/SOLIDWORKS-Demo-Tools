// <copyright file="ITaskPaneViewModel.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Drawing;
using JSR.BaseClassLibrary;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace PropertyManager
{
    /// <summary>
    /// Interface for logic for <see cref="TaskpaneView"/>.
    /// </summary>
    public interface ITaskPaneViewModel
    {
        /// <summary>
        /// Gets the settings for the application.
        /// </summary>
        ISettings Settings { get; }

        /// <summary>
        /// Gets or sets a value indicating whether property change notification is enabled.
        /// </summary>
        bool IsEnabled { get; set; }

        /// <summary>
        /// Gets the document title.
        /// </summary>
        string DocumentTitle { get; }

        /// <summary>
        /// Gets a value indicating whether the active document is read-only.
        /// </summary>
        bool IsReadOnly { get; }

        /// <summary>
        /// Gets the SolidWorks type for the active document.
        /// </summary>
        swDocumentTypes_e SolidWorksDocumentType { get; }

        /// <summary>
        /// Gets the document type (<see cref="swDocumentTypes_e"/>) as an integer value.
        /// </summary>
        int DocumentType { get; }

        /// <summary>
        /// Gets or sets the name of the active configuration.
        /// </summary>
        string ActiveConfigurationName { get; set; }

        /// <summary>
        /// Gets a value indicating whether the <see cref="ActiveConfigurationName"/> is the active configuration in SolidWorks.
        /// </summary>
        bool IsActiveConfiguration { get; }

        /// <summary>
        /// Gets a value indicating whether the configuration is renamable.
        /// </summary>
        bool CanChangeConfigurationName { get; }

        /// <summary>
        /// Gets a value indicating whether the configuration's description is renamable.
        /// </summary>
        bool CanChangeConfigurationDescription { get; }

        /// <summary>
        /// Gets a list of the configuration names.
        /// </summary>
        ObservableCollection<string> ConfigurationNames { get; }

        /// <summary>
        /// Gets or sets the Number custom property value in the active document.
        /// </summary>
        string Number { get; set; }

        /// <summary>
        /// Gets the Number custom property value from a drawing's reference component.
        /// </summary>
        string DrawingReferenceNumber { get; }

        /// <summary>
        /// Gets a value indicating whether the drawing's reference component contains a Number custom property and if it's value is different than the current Number value.
        /// </summary>
        bool DrawingReferenceNumberExists { get; }

        /// <summary>
        /// Gets or sets the Description custom property value in the active document.
        /// </summary>
        string Description { get; set; }

        /// <summary>
        /// Gets the Description custom property value from a drawing's reference component.
        /// </summary>
        string DrawingReferenceDescription { get; }

        /// <summary>
        /// Gets a value indicating whether the drawing's reference component contains a Description custom property and if it's value is different than the current Description value.
        /// </summary>
        bool DrawingReferenceDescriptionExists { get; }

        /// <summary>
        /// Gets or sets the Material custom property value in the active document.
        /// </summary>
        string Material { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the Material custom property value should be a linked value.
        /// </summary>
        bool IsMaterialLinked { get; set; }

        /// <summary>
        /// Gets or sets the Process custom property value in the active document.
        /// </summary>
        string Process { get; set; }

        /// <summary>
        /// Gets or sets the Finish custom property value in the active document.
        /// </summary>
        string Finish { get; set; }

        /// <summary>
        /// Gets or sets the Weight custom property value in the active document.
        /// </summary>
        string Weight { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the Weight custom property value should be a linked value.
        /// </summary>
        bool IsWeightLinked { get; set; }

        /// <summary>
        /// Gets or sets the Vendor custom property value in the active document.
        /// </summary>
        string Vendor { get; set; }

        /// <summary>
        /// Gets or sets the Vendor Number custom property value in the active document.
        /// </summary>
        string VendorNumber { get; set; }

        /// <summary>
        /// Gets or sets the Cost custom property value in the active document.
        /// </summary>
        string Cost { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the Cost custom property value should be a linked value.
        /// </summary>
        bool IsCostLinked { get; set; }

        /// <summary>
        /// Gets or sets the Created By custom property value in the active document.
        /// </summary>
        string CreatedBy { get; set; }

        /// <summary>
        /// Gets or sets the Date Create custom property value in the active document.
        /// </summary>
        string DateCreated { get; set; }

        /// <summary>
        /// Gets or sets the Approved By custom property value in the active document.
        /// </summary>
        string ApprovedBy { get; set; }

        /// <summary>
        /// Gets or sets the Date Approved custom property value in the active document.
        /// </summary>
        string DateApproved { get; set; }

        /// <summary>
        /// Gets or sets the Revision custom property value in the active document.
        /// </summary>
        string Revision { get; set; }

        /// <summary>
        /// Gets the Revision custom property value from a drawing's reference component.
        /// </summary>
        string DrawingReferenceRevision { get; }

        /// <summary>
        /// Gets a value indicating whether the drawing's reference component contains a Revision custom property and if it's value is different than the current Number value.
        /// </summary>
        bool DrawingReferenceRevisionExists { get; }

        /// <summary>
        /// Gets or sets the Status custom property value in the active document.
        /// </summary>
        string Status { get; set; }

        /// <summary>
        /// Gets the Status custom property value from a drawing's reference component.
        /// </summary>
        string DrawingReferenceStatus { get; }

        /// <summary>
        /// Gets a value indicating whether the drawing's reference component contains a Status custom property and if it's value is different than the current Number value.
        /// </summary>
        bool DrawingReferenceStatusExists { get; }

        /// <summary>
        /// Gets or sets the Project custom property value in the active document.
        /// </summary>
        string Project { get; set; }

        /// <summary>
        /// Gets the Project custom property value from a drawing's reference component.
        /// </summary>
        string DrawingReferenceProject { get; }

        /// <summary>
        /// Gets a value indicating whether the drawing's reference component contains a Project custom property and if it's value is different than the current Number value.
        /// </summary>
        bool DrawingReferenceProjectExists { get; }

        /// <summary>
        /// Gets or sets the Customer custom property value in the active document.
        /// </summary>
        string Customer { get; set; }

        /// <summary>
        /// Gets the Customer custom property value from a drawing's reference component.
        /// </summary>
        string DrawingReferenceCustomer { get; }

        /// <summary>
        /// Gets a value indicating whether the drawing's reference component contains a Customer custom property and if it's value is different than the current Number value.
        /// </summary>
        bool DrawingReferenceCustomerExists { get; }

        /// <summary>
        /// Gets a Command to activate the currently selected configuration.
        /// </summary>
        DelegateCommand ActivateConfigurationCommand { get; }

        /// <summary>
        /// Gets a Command to show the properties for the Active Configuration in SolidWorks.
        /// </summary>
        DelegateCommand ShowConfigurationPropertiesCommand { get; }

        /// <summary>
        /// Gets a Command to rename the active configuration.
        /// </summary>
        DelegateCommand ChangeConfigurationNameCommand { get; }

        /// <summary>
        /// Gets a Command that renames the selected configuration to its Number value.
        /// </summary>
        DelegateCommand ChangeConfigurationDescriptionCommand { get; }

        /// <summary>
        /// Gets a Command to get the drawing's reference properties.
        /// </summary>
        DelegateCommand GetDrawingRefrerencePropertiesCommand { get; }

        /// <summary>
        /// Gets a Command to set <see cref="Number"/> value to <see cref="DrawingReferenceNumber"/> value.
        /// </summary>
        DelegateCommand GetDrawingReferenceNumberCommand { get; }

        /// <summary>
        /// Gets a Command to set <see cref="Description"/> value to <see cref="DrawingReferenceDescription"/> value.
        /// </summary>
        DelegateCommand GetDrawingReferenceDescriptionCommand { get; }

        /// <summary>
        /// Gets a Command that sets <see cref="Revision"/> to <see cref="DrawingReferenceRevision"/> value.
        /// </summary>
        DelegateCommand GetDrawingReferenceRevisionCommand { get; }

        /// <summary>
        /// Gets a Command that sets <see cref="Status"/> to <see cref="DrawingReferenceStatus"/> value.
        /// </summary>
        DelegateCommand GetDrawingReferenceStatusCommand { get; }

        /// <summary>
        /// Gets a Command that sets <see cref="Customer"/> to <see cref="DrawingReferenceCustomer"/> value.
        /// </summary>
        DelegateCommand GetDrawingReferenceCustomerCommand { get; }

        /// <summary>
        /// Gets a Command that sets <see cref="Project"/> to <see cref="DrawingReferenceProject"/> value.
        /// </summary>
        DelegateCommand GetDrawingReferenceProjectCommand { get; }

        /// <summary>
        /// Gets a Command to generate a new Number.
        /// </summary>
        DelegateCommand GenerateNumberCommand { get; }

        /// <summary>
        /// Gets a Command to copy the Number value to the clipboard.
        /// </summary>
        DelegateCommand CopyPartNumberCommand { get; }

        /// <summary>
        /// Gets a Command that shows the options dialog.
        /// </summary>
        DelegateCommandParam ShowOptionsCommand { get; }

        /// <summary>
        /// Gets a Command that refreshes the values of all properties to their corresponding custom properties.
        /// </summary>
        DelegateCommand RefreshCommand { get; }

        /// <summary>
        /// Gets a Command to create a new serial number and copy it to the clipboard.
        /// </summary>
        DelegateCommand SimpleNumberCommand { get; }
    }
}