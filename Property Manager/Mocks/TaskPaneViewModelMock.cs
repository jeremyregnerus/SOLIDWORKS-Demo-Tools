// <copyright file="TaskPaneViewModelMock.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.Serialization.Json;
using System.Text;
using System.Threading.Tasks;
using JSR.BaseClassLibrary;
using SolidWorks.Interop.swconst;

namespace PropertyManager.Mocks
{
    /// <summary>
    /// Represents either a part or an assembly document.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.OrderingRules", "SA1201:Elements should appear in the correct order", Justification = "Mock Class")]
    public class TaskPaneViewModelMock : BaseClass, ITaskPaneViewModel
    {
        /// <inheritdoc/>
        public ISettings Settings => new SettingsMock();

        /// <inheritdoc/>
        public bool IsEnabled { get => Settings.PropertyEditingEnabled; set => Settings.PropertyEditingEnabled = value; }

        /// <inheritdoc/>
        public string DocumentTitle => "Sample Document";

        /// <inheritdoc/>
        public bool IsReadOnly => false;

        /// <inheritdoc/>
        public swDocumentTypes_e SolidWorksDocumentType => swDocumentTypes_e.swDocPART;

        /// <inheritdoc/>
        public int DocumentType => (int)SolidWorksDocumentType;

        /// <inheritdoc/>
        public string ActiveConfigurationName { get; set; } = "Configuration 1";

        /// <inheritdoc/>
        public bool IsActiveConfiguration => true;

        /// <inheritdoc/>
        public bool CanChangeConfigurationName => true;

        /// <inheritdoc/>
        public bool CanChangeConfigurationDescription => true;

        /// <inheritdoc/>
        public ObservableCollection<string> ConfigurationNames => new ObservableCollection<string>() { "Configuration 1", "Configuration 2", "Configuration 3" };

        /// <inheritdoc/>
        public string Number { get; set; } = JSR.NumberGenerator.SerialNumber.GetFormattedSerialNumber();

        /// <inheritdoc/>
        public string DrawingReferenceNumber => "1234-5678";

        /// <inheritdoc/>
        public bool DrawingReferenceNumberExists => !string.IsNullOrEmpty(DrawingReferenceNumber);

        /// <inheritdoc/>
        public string Description { get; set; } = "Component Description";

        /// <inheritdoc/>
        public string DrawingReferenceDescription => "Child Component of Drawing Description";

        /// <inheritdoc/>
        public bool DrawingReferenceDescriptionExists => !string.IsNullOrEmpty(DrawingReferenceDescription);

        /// <inheritdoc/>
        public string Material { get; set; } = "Material Value";

        /// <inheritdoc/>
        public bool IsMaterialLinked { get; set; } = false;

        private string process;

        /// <inheritdoc/>
        public string Process { get => process; set => SetValue(value, ref process); }

        private string finish;

        /// <inheritdoc/>
        public string Finish { get => finish; set => SetValue(value, ref finish); }

        private string weight;

        /// <inheritdoc/>
        public string Weight { get => weight; set => SetValue(value, ref weight); }

        private bool isWeightLinked;

        /// <inheritdoc/>
        public bool IsWeightLinked { get => isWeightLinked; set => SetValue(value, ref isWeightLinked); }

        private string vendor;

        /// <inheritdoc/>
        public string Vendor { get => vendor; set => SetValue(value, ref vendor); }

        private string vendorNumber;

        /// <inheritdoc/>
        public string VendorNumber { get => vendorNumber; set => SetValue(value, ref vendorNumber); }

        private string cost;

        /// <inheritdoc/>
        public string Cost { get => cost; set => SetValue(value, ref cost); }

        private bool isCostLinked;

        /// <inheritdoc/>
        public bool IsCostLinked { get => isCostLinked; set => SetValue(value, ref isCostLinked); }

        private string createdBy;

        /// <inheritdoc/>
        public string CreatedBy { get => createdBy; set => SetValue(value, ref createdBy); }

        private string dateCreated;

        /// <inheritdoc/>
        public string DateCreated { get => dateCreated; set => SetValue(value, ref dateCreated); }

        private string approvedBy;

        /// <inheritdoc/>
        public string ApprovedBy { get => approvedBy; set => SetValue(value, ref approvedBy); }

        private string dateApproved;

        /// <inheritdoc/>
        public string DateApproved { get => dateApproved; set => SetValue(value, ref dateApproved); }

        private string revision;

        /// <inheritdoc/>
        public string Revision { get => revision; set => SetValue(value, ref revision); }

        /// <inheritdoc/>
        public string DrawingReferenceRevision => "B";

        /// <inheritdoc/>
        public bool DrawingReferenceRevisionExists => !string.IsNullOrEmpty(DrawingReferenceRevision);

        private string status;

        /// <inheritdoc/>
        public string Status { get => status; set => SetValue(value, ref status); }

        /// <inheritdoc/>
        public string DrawingReferenceStatus => "Released";

        /// <inheritdoc/>
        public bool DrawingReferenceStatusExists => !string.IsNullOrEmpty(DrawingReferenceStatus);

        private string project;

        /// <inheritdoc/>
        public string Project { get => project; set => SetValue(value, ref project); }

        /// <inheritdoc/>
        public string DrawingReferenceProject => "Testing Project";

        /// <inheritdoc/>
        public bool DrawingReferenceProjectExists => !string.IsNullOrEmpty(DrawingReferenceProject);

        private string customer;

        /// <inheritdoc/>
        public string Customer { get => customer; set => SetValue(value, ref customer); }

        /// <inheritdoc/>
        public string DrawingReferenceCustomer => "Test Customer";

        /// <inheritdoc/>
        public bool DrawingReferenceCustomerExists => !string.IsNullOrEmpty(DrawingReferenceCustomer);

        /// <inheritdoc/>
        public DelegateCommand ActivateConfigurationCommand => new DelegateCommand(SampleAction);

        /// <inheritdoc/>
        public DelegateCommand ShowConfigurationPropertiesCommand => new DelegateCommand(SampleAction);

        /// <inheritdoc/>
        public DelegateCommand ChangeConfigurationNameCommand => new DelegateCommand(SampleAction);

        /// <inheritdoc/>
        public DelegateCommand ChangeConfigurationDescriptionCommand => new DelegateCommand(SampleAction);

        /// <inheritdoc/>
        public DelegateCommand GetDrawingRefrerencePropertiesCommand => new DelegateCommand(SampleAction);

        /// <inheritdoc/>
        public DelegateCommand GetDrawingReferenceNumberCommand => new DelegateCommand(SampleAction);

        /// <inheritdoc/>
        public DelegateCommand GetDrawingReferenceDescriptionCommand => new DelegateCommand(SampleAction);

        /// <inheritdoc/>
        public DelegateCommand GetDrawingReferenceRevisionCommand => new DelegateCommand(SampleAction);

        /// <inheritdoc/>
        public DelegateCommand GetDrawingReferenceStatusCommand => new DelegateCommand(SampleAction);

        /// <inheritdoc/>
        public DelegateCommand GetDrawingReferenceCustomerCommand => new DelegateCommand(SampleAction);

        /// <inheritdoc/>
        public DelegateCommand GetDrawingReferenceProjectCommand => new DelegateCommand(SampleAction);

        /// <inheritdoc/>
        public DelegateCommand GenerateNumberCommand => new DelegateCommand(SampleAction);

        /// <inheritdoc/>
        public DelegateCommand CopyPartNumberCommand => new DelegateCommand(SampleAction);

        /// <inheritdoc/>
        public DelegateCommandParam ShowOptionsCommand => new DelegateCommandParam(SampleActionWithParam);

        /// <inheritdoc/>
        public DelegateCommand RefreshCommand => new DelegateCommand(SampleAction);

        /// <inheritdoc/>
        public DelegateCommand SimpleNumberCommand => new DelegateCommand(SampleAction);

        private static void SampleAction()
        {
        }

        private static void SampleActionWithParam(object param)
        {
        }
    }
}
