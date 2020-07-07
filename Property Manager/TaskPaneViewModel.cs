// <copyright file="TaskPaneViewModel.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;
using JSR.BaseClassLibrary;
using JSR.NumberGenerator;
using JSR.Serialization;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;

namespace PropertyManager
{
    /// <summary>
    /// ViewModel for PropertyTaskPaneView.
    /// </summary>
    public class TaskPaneViewModel : BaseClass, ITaskPaneViewModel
    {
        private const string DOCUMENTPROPERTIES = "Document Properties";

        private const string NUMBER = "Number";
        private const string DESCRIPTION = "Description";
        private const string MATERIAL = "Material";
        private const string PROCESS = "Process";
        private const string FINISH = "Finish";
        private const string WEIGHT = "Weight";
        private const string VENDOR = "Vendor";
        private const string VENDORNUMBER = "Vendor Number";
        private const string COST = "Cost";
        private const string CREATEDBY = "Created By";
        private const string DATECREATED = "Date Created";
        private const string APPROVEDBY = "Approved By";
        private const string DATEAPPROVED = "Date Approved";
        private const string REVISION = "Revision";
        private const string STATUS = "Status";
        private const string PROJECT = "Project";
        private const string CUSTOMER = "Customer";

        private const string UNITOFMEASURE = "Unit of Measure";

        private const string LINKEDMATERIAL = "SW-Material";
        private const string LINKEDWEIGHT = "SW-Mass";
        private const string LINKEDCOST = "SW-Cost-TotalCost";

        private readonly SldWorks swApp;

        private Settings settings = new Settings();

        private ModelDoc2 swActiveDocument;
        private ModelDoc2 swReferenceDocument;

        private ObservableCollection<string> configurationNames;
        private string activeConfigurationName;
        private string childConfigurationName;

        // DelegateCommands
        private DelegateCommand activateConfigurationCommand;
        private DelegateCommand showConfigurationPropertiesCommand;
        private DelegateCommand renameConfigurationCommand;
        private DelegateCommand copyPartNumberCommand;
        private DelegateCommand generateNumberCommand;
        private DelegateCommand simpleNumberCommand;
        private DelegateCommand getChildNumberCommand;
        private DelegateCommand getChildDescriptionCommand;
        private DelegateCommand getChildProjectCommand;
        private DelegateCommand getChildStateCommand;
        private DelegateCommand getChildCustomerCommand;
        private DelegateCommandParam showOptionsCommand;
        private DelegateCommand refreshCommand;
        private DelegateCommand getChildPropertiesCommand;
        private DelegateCommand renameConfigurationDescriptionCommand;
        private DelegateCommand getChildRevisionCommand;

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskPaneViewModel"/> class.
        /// </summary>
        /// <param name="swApp">Reference to the SolidWorks application.</param>
        public TaskPaneViewModel(SldWorks swApp)
        {
            this.swApp = swApp;
            settings = PropertyManager.Settings.Load();

            ToggleDocChangeNotification(settings.PropertyEditingEnabled);
        }

        /// <inheritdoc/>
        public ISettings Settings
        {
            get => settings;
        }

        /// <inheritdoc/>
        public bool IsEnabled
        {
            get => settings.PropertyEditingEnabled;

            set
            {
                if (value != settings.PropertyEditingEnabled)
                {
                    settings.PropertyEditingEnabled = value;

                    NotifyPropertyChanged(nameof(IsEnabled));

                    ToggleDocChangeNotification(value);

                    PropertyManager.Settings.Save(settings);
                }
            }
        }

        /// <inheritdoc/>
        public string DocumentTitle
        {
            get => swActiveDocument == null ? "No Document Loaded" : swActiveDocument.GetTitle();

            private set
            {
                swActiveDocument.SetTitle2(value);
                swActiveDocument.SetSaveFlag();

                NotifyPropertyChanged(nameof(DocumentTitle));
            }
        }

        /// <inheritdoc/>
        public bool IsReadOnly
        {
            get => swActiveDocument == null || swActiveDocument.IsOpenedReadOnly();
        }

        // TODO: Document Type is created two separate ways.

        /// <inheritdoc/>
        public swDocumentTypes_e SolidWorksDocumentType
        {
            get => (swDocumentTypes_e)swActiveDocument.GetType();
        }

        /// <inheritdoc/>
        public int DocumentType
        {
            get => swActiveDocument == null ? 0 : swActiveDocument.GetType();
        }

        /// <inheritdoc/>
        public string ActiveConfigurationName
        {
            get => string.IsNullOrEmpty(activeConfigurationName) ? DOCUMENTPROPERTIES : activeConfigurationName;

            set
            {
                if (value == DOCUMENTPROPERTIES)
                {
                    value = string.Empty;
                }

                if (value == activeConfigurationName)
                {
                    return;
                }

                activeConfigurationName = value;

                if (!string.IsNullOrEmpty(activeConfigurationName) && settings.SwitchConfigurationsAutomatically && swActiveDocument.ConfigurationManager.ActiveConfiguration.Name != activeConfigurationName)
                {
                    swActiveDocument.ShowConfiguration2(activeConfigurationName);
                }

                NotifyAllPropertiesChanged();

                if (SolidWorksDocumentType != swDocumentTypes_e.swDocDRAWING || swReferenceDocument != null)
                {
                    SetDefaultValues();
                }
            }
        }

        /// <inheritdoc/>
        public bool IsActiveConfiguration
        {
            get
            {
                if (swActiveDocument == null || SolidWorksDocumentType == swDocumentTypes_e.swDocDRAWING || SolidWorksDocumentType == swDocumentTypes_e.swDocNONE)
                {
                    return true;
                }

                return activeConfigurationName == swActiveDocument.ConfigurationManager.ActiveConfiguration.Name;
            }
        }

        /// <inheritdoc/>
        public bool CanChangeConfigurationName
        {
            get
            {
                if (string.IsNullOrEmpty(activeConfigurationName))
                {
                    return false;
                }

                Configuration swConfig = swActiveDocument.GetConfigurationByName(activeConfigurationName);

                if (swConfig == null)
                {
                    return false;
                }

                return swConfig.Name != Number;
            }
        }

        /// <inheritdoc/>
        public bool CanChangeConfigurationDescription
        {
            get
            {
                if (string.IsNullOrEmpty(activeConfigurationName))
                {
                    return false;
                }

                Configuration swConfig = swActiveDocument.GetConfigurationByName(activeConfigurationName);

                if (swConfig == null)
                {
                    return false;
                }

                return swConfig.Description != Description;
            }
        }

        /// <inheritdoc/>
        public ObservableCollection<string> ConfigurationNames
        {
            get => configurationNames;

            private set { SetValue(value, ref configurationNames); }
        }

        /// <inheritdoc/>
        public string Number
        {
            get => GetCustomPropertyValue(NUMBER);

            set
            {
                if (value != Number)
                {
                    SetCustomPropertyValue(value, NUMBER);

                    NotifyPropertyChanged(nameof(CanChangeConfigurationName));
                    NotifyPropertyChanged(nameof(DrawingReferenceNumberExists));

                    if (string.IsNullOrEmpty(activeConfigurationName))
                    {
                        if (settings.RenameDocumentToNumber)
                        {
                            DocumentTitle = value;
                        }
                        else if (settings.RenameDocumentToNumberDescription)
                        {
                            DocumentTitle = $"{value} - {Description}";
                        }
                    }
                }
            }
        }

        /// <inheritdoc/>
        public string DrawingReferenceNumber
        {
            get => GetCustomPropertyValueFromReferenceDocument(NUMBER);
        }

        // TODO: Determine if there's a way to determine reference value exists and different with a converter.

        /// <inheritdoc/>
        public bool DrawingReferenceNumberExists
        {
            get => !string.IsNullOrEmpty(DrawingReferenceNumber) && DrawingReferenceNumber != Number;
        }

        /// <inheritdoc/>
        public string Description
        {
            get => GetCustomPropertyValue(DESCRIPTION);

            set
            {
                SetCustomPropertyValue(value, DESCRIPTION);
                NotifyPropertyChanged(nameof(CanChangeConfigurationDescription));
                NotifyPropertyChanged(nameof(DrawingReferenceDescriptionExists));

                if (settings.RenameDocumentToDescription && string.IsNullOrEmpty(activeConfigurationName))
                {
                    DocumentTitle = value;
                }

                if (settings.RenameDocumentToNumberDescription && string.IsNullOrEmpty(activeConfigurationName))
                {
                    DocumentTitle = $"{Number} - {value}";
                }
            }
        }

        /// <inheritdoc/>
        public string DrawingReferenceDescription
        {
            get => GetCustomPropertyValueFromReferenceDocument(DESCRIPTION);
        }

        /// <inheritdoc/>
        public bool DrawingReferenceDescriptionExists
        {
            get => !string.IsNullOrEmpty(DrawingReferenceDescription) && DrawingReferenceDescription != Description;
        }

        /// <inheritdoc/>
        public string Material
        {
            get => GetCustomPropertyValue(MATERIAL, true);

            set
            {
                if (SetCustomPropertyValue(value, MATERIAL))
                {
                    NotifyPropertyChanged(nameof(IsMaterialLinked));
                }
            }
        }

        /// <inheritdoc/>
        public bool IsMaterialLinked
        {
            get => GetCustomPropertyValue(MATERIAL) == GetLinkedValueExpression(LINKEDMATERIAL);

            set
            {
                if (value != IsMaterialLinked)
                {
                    if (value)
                    {
                        Material = GetLinkedValueExpression(LINKEDMATERIAL);
                    }
                    else
                    {
                        Material = GetCustomPropertyValue(MATERIAL, true);
                    }
                }
            }
        }

        /// <inheritdoc/>
        public string Process
        {
            get => GetCustomPropertyValue(PROCESS);

            set => SetCustomPropertyValue(value, PROCESS);
        }

        /// <inheritdoc/>
        public string Finish
        {
            get => GetCustomPropertyValue(FINISH);

            set => SetCustomPropertyValue(value, FINISH);
        }

        /// <inheritdoc/>
        public string Weight
        {
            get => GetCustomPropertyValue(WEIGHT, true);

            set
            {
                if (SetCustomPropertyValue(value, WEIGHT))
                {
                    NotifyPropertyChanged(nameof(IsWeightLinked));
                }
            }
        }

        /// <inheritdoc/>
        public bool IsWeightLinked
        {
            get => GetCustomPropertyValue(WEIGHT) == $"{GetLinkedValueExpression(LINKEDWEIGHT)} {GetMassSuffix()}";

            set
            {
                if (value)
                {
                    Weight = $"{GetLinkedValueExpression(LINKEDWEIGHT)} {GetMassSuffix()}";
                }
                else
                {
                    Weight = GetCustomPropertyValue(WEIGHT, true);
                }

                NotifyPropertyChanged(nameof(IsWeightLinked));
            }
        }

        /// <inheritdoc/>
        public string Vendor
        {
            get => GetCustomPropertyValue(VENDOR);

            set => SetCustomPropertyValue(value, VENDOR);
        }

        /// <inheritdoc/>
        public string VendorNumber
        {
            get => GetCustomPropertyValue(VENDORNUMBER);

            set => SetCustomPropertyValue(value, VENDORNUMBER);
        }

        /// <inheritdoc/>
        public string Cost
        {
            get => GetCustomPropertyValue(COST, true);

            set
            {
                if (SetCustomPropertyValue(value, COST))
                {
                    NotifyPropertyChanged(nameof(IsCostLinked));
                }
            }
        }

        /// <inheritdoc/>
        public bool IsCostLinked
        {
            get => GetCustomPropertyValue(COST) == GetLinkedValueExpression(LINKEDCOST);

            set
            {
                if (value != IsCostLinked)
                {
                    if (value)
                    {
                        Cost = GetLinkedValueExpression(LINKEDCOST);
                    }
                    else
                    {
                        Cost = GetCustomPropertyValue(COST, true);
                    }
                }
            }
        }

        /// <inheritdoc/>
        public string CreatedBy
        {
            get => GetCustomPropertyValue(CREATEDBY);

            set => SetCustomPropertyValue(value, CREATEDBY);
        }

        /// <inheritdoc/>
        public string DateCreated
        {
            get => GetCustomPropertyValue(DATECREATED);

            set => SetCustomPropertyValue(value, DATECREATED);
        }

        /// <inheritdoc/>
        public string ApprovedBy
        {
            get => GetCustomPropertyValue(APPROVEDBY);

            set => SetCustomPropertyValue(value, APPROVEDBY);
        }

        /// <inheritdoc/>
        public string DateApproved
        {
            get => GetCustomPropertyValue(DATEAPPROVED);

            set => SetCustomPropertyValue(value, DATEAPPROVED);
        }

        /// <inheritdoc/>
        public string Revision
        {
            get => GetCustomPropertyValue(REVISION);

            set
            {
                if (SetCustomPropertyValue(value, REVISION))
                {
                    NotifyPropertyChanged(nameof(DrawingReferenceRevisionExists));
                }
            }
        }

        /// <inheritdoc/>
        public string DrawingReferenceRevision
        {
            get => swReferenceDocument == null ? string.Empty : GetCustomPropertyValueFromReferenceDocument(REVISION);
        }

        /// <inheritdoc/>
        public bool DrawingReferenceRevisionExists
        {
            get => !string.IsNullOrEmpty(DrawingReferenceRevision) && DrawingReferenceRevision != Revision;
        }

        /// <inheritdoc/>
        public string Status
        {
            get => GetCustomPropertyValue(STATUS);

            set
            {
                if (SetCustomPropertyValue(value, STATUS))
                {
                    NotifyPropertyChanged(nameof(DrawingReferenceStatusExists));
                }
            }
        }

        /// <inheritdoc/>
        public string DrawingReferenceStatus
        {
            get => swReferenceDocument == null ? string.Empty : GetCustomPropertyValueFromReferenceDocument(STATUS);
        }

        /// <inheritdoc/>
        public bool DrawingReferenceStatusExists
        {
            get => !string.IsNullOrEmpty(DrawingReferenceStatus) && DrawingReferenceStatus != Status;
        }

        /// <inheritdoc/>
        public string Project
        {
            get => GetCustomPropertyValue(PROJECT);

            set
            {
                if (SetCustomPropertyValue(value, PROJECT))
                {
                    NotifyPropertyChanged(nameof(DrawingReferenceProjectExists));
                }
            }
        }

        /// <inheritdoc/>
        public string DrawingReferenceProject
        {
            get => GetCustomPropertyValueFromReferenceDocument(PROJECT);
        }

        /// <inheritdoc/>
        public bool DrawingReferenceProjectExists
        {
            get => !string.IsNullOrEmpty(DrawingReferenceProject) && DrawingReferenceProject != Project;
        }

        /// <inheritdoc/>
        public string Customer
        {
            get => GetCustomPropertyValue(CUSTOMER);

            set
            {
                if (SetCustomPropertyValue(value, CUSTOMER))
                {
                    NotifyPropertyChanged(nameof(DrawingReferenceCustomerExists));
                }
            }
        }

        /// <inheritdoc/>
        public string DrawingReferenceCustomer
        {
            get => GetCustomPropertyValueFromReferenceDocument(CUSTOMER);
        }

        /// <inheritdoc/>
        public bool DrawingReferenceCustomerExists
        {
            get => !string.IsNullOrEmpty(DrawingReferenceCustomer) && DrawingReferenceCustomer != Customer;
        }

        /// <inheritdoc/>
        public DelegateCommand ActivateConfigurationCommand
        {
            get => activateConfigurationCommand ?? (activateConfigurationCommand = new DelegateCommand(() => swActiveDocument.ShowConfiguration2(activeConfigurationName)));
        }

        /// <inheritdoc/>
        public DelegateCommand ShowConfigurationPropertiesCommand
        {
            get => showConfigurationPropertiesCommand ?? (showConfigurationPropertiesCommand = new DelegateCommand(() => ActiveConfigurationName = swActiveDocument.ConfigurationManager.ActiveConfiguration.Name));
        }

        /// <inheritdoc/>
        public DelegateCommand ChangeConfigurationNameCommand
        {
            get => renameConfigurationCommand ?? (renameConfigurationCommand = new DelegateCommand(RenameConfiguration));
        }

        /// <inheritdoc/>
        public DelegateCommand ChangeConfigurationDescriptionCommand
        {
            get => renameConfigurationDescriptionCommand ?? (renameConfigurationDescriptionCommand = new DelegateCommand(RenameConfigurationDescription));
        }

        /// <inheritdoc/>
        public DelegateCommand GetDrawingReferenceNumberCommand
        {
            get => getChildNumberCommand ?? (getChildNumberCommand = new DelegateCommand(() => Number = DrawingReferenceNumber));
        }

        /// <inheritdoc/>
        public DelegateCommand GetDrawingReferenceDescriptionCommand
        {
            get => getChildDescriptionCommand ?? (getChildDescriptionCommand = new DelegateCommand(() => Description = DrawingReferenceDescription));
        }

        /// <inheritdoc/>
        public DelegateCommand GetDrawingReferenceProjectCommand
        {
            get => getChildProjectCommand ?? (getChildProjectCommand = new DelegateCommand(() => Project = DrawingReferenceProject));
        }

        /// <inheritdoc/>
        public DelegateCommand GetDrawingReferenceStatusCommand
        {
            get => getChildStateCommand ?? (getChildStateCommand = new DelegateCommand(() => Status = DrawingReferenceStatus));
        }

        /// <inheritdoc/>
        public DelegateCommand GetDrawingReferenceCustomerCommand
        {
            get => getChildCustomerCommand ?? (getChildCustomerCommand = new DelegateCommand(() => Customer = DrawingReferenceCustomer));
        }

        /// <inheritdoc/>
        public DelegateCommand GenerateNumberCommand
        {
            get => generateNumberCommand ?? (generateNumberCommand = new DelegateCommand(() => Number = SerialNumber.GetSerialNumber()));
        }

        /// <inheritdoc/>
        public DelegateCommand CopyPartNumberCommand
        {
            get => copyPartNumberCommand ?? (copyPartNumberCommand = new DelegateCommand(() => Clipboard.SetText(Number)));
        }

        /// <inheritdoc/>
        public DelegateCommandParam ShowOptionsCommand
        {
            get { return showOptionsCommand ?? (showOptionsCommand = new DelegateCommandParam(ShowOptions)); }
        }

        /// <inheritdoc/>
        public DelegateCommand RefreshCommand
        {
            get => refreshCommand ?? (refreshCommand = new DelegateCommand(() => NotifyAllPropertiesChanged()));
        }

        /// <inheritdoc/>
        public DelegateCommand GetDrawingRefrerencePropertiesCommand
        {
            get => getChildPropertiesCommand ?? (getChildPropertiesCommand = new DelegateCommand(UpdateValuesFromReference));
        }

        /// <inheritdoc/>
        public DelegateCommand GetDrawingReferenceRevisionCommand
        {
            get => getChildRevisionCommand ?? (getChildRevisionCommand = new DelegateCommand(() => Revision = DrawingReferenceRevision));
        }

        /// <inheritdoc/>
        public DelegateCommand SimpleNumberCommand
        {
            get => simpleNumberCommand ?? (simpleNumberCommand = new DelegateCommand(() => Clipboard.SetText(SerialNumber.GetSerialNumber())));
        }

        // TODO: This should likely be a set method not a property.

        /// <summary>
        /// Gets or sets the active SolidWorks document.
        /// </summary>
        private ModelDoc2 SwModelDoc
        {
            get => SwModelDoc;

            set
            {
                if (swActiveDocument != null)
                {
                    RemoveHandlers();
                }

                swReferenceDocument = null;
                swActiveDocument = value;

                NotifyPropertyChanged(nameof(DocumentType));
                NotifyPropertyChanged(nameof(DocumentTitle));
                NotifyPropertyChanged(nameof(IsReadOnly));
                NotifyAllPropertiesChanged();

                if (swActiveDocument == null)
                {
                    return;
                }

                AddHandlers();

                ConfigurationNames = new ObservableCollection<string>() { DOCUMENTPROPERTIES };

                if (SolidWorksDocumentType == swDocumentTypes_e.swDocDRAWING)
                {
                    GetDrawingReference();
                    ActiveConfigurationName = DOCUMENTPROPERTIES;
                }
                else
                {
                    foreach (string configurationName in swActiveDocument.GetConfigurationNames())
                    {
                        ConfigurationNames.Add(configurationName);
                    }

                    if (settings.UseConfigurationSpecificProperties)
                    {
                        ActiveConfigurationName = swActiveDocument.ConfigurationManager.ActiveConfiguration.Name;
                    }
                    else
                    {
                        ActiveConfigurationName = DOCUMENTPROPERTIES;
                    }
                }
            }
        }

        /// <summary>
        /// Gets a custom property from the active document.
        /// </summary>
        /// <param name="customPropertyName">Name of the custom property value to retrieve.</param>
        /// <param name="getResolvedValue">True if the value should use the resolved value or the saved value.</param>
        /// <returns>The value of the custom property.</returns>
        private string GetCustomPropertyValue(string customPropertyName, bool getResolvedValue = false)
        {
            if (swActiveDocument == null)
            {
                return string.Empty;
            }

            swCustomInfoGetResult_e result = (swCustomInfoGetResult_e)swActiveDocument.Extension.CustomPropertyManager[activeConfigurationName].Get5(customPropertyName, true, out string value, out string resolvedValue, out bool wasResolved);

            if (result == swCustomInfoGetResult_e.swCustomInfoGetResult_NotPresent)
            {
                return string.Empty;
            }

            if (getResolvedValue && wasResolved)
            {
                return resolvedValue;
            }
            else
            {
                return value;
            }
        }

        /// <summary>
        /// Gets a custom property value from the reference document.
        /// </summary>
        /// <param name="customPropertyName">Name of the custom property value to retrieve.</param>
        /// <returns>The value of the custom property.</returns>
        private string GetCustomPropertyValueFromReferenceDocument(string customPropertyName)
        {
            if (swReferenceDocument == null)
            {
                return string.Empty;
            }

            swCustomInfoGetResult_e result = (swCustomInfoGetResult_e)swReferenceDocument.Extension.CustomPropertyManager[childConfigurationName].Get5(customPropertyName, true, out _, out string resolvedValue, out _);

            if (result == swCustomInfoGetResult_e.swCustomInfoGetResult_NotPresent)
            {
                result = (swCustomInfoGetResult_e)swReferenceDocument.Extension.CustomPropertyManager[string.Empty].Get5(customPropertyName, true, out _, out resolvedValue, out _);

                if (result == swCustomInfoGetResult_e.swCustomInfoGetResult_NotPresent)
                {
                    return string.Empty;
                }
                else
                {
                    return resolvedValue;
                }
            }
            else
            {
                return resolvedValue;
            }
        }

        /// <summary>
        /// Gets a custom property value in string format from linked text.
        /// </summary>
        /// <param name="linkedTextPrefix">String value that preceeds the specific linked text found in <see cref="PropertyNames"/>.</param>
        /// <returns>Human readable string of the linked porperty's value.</returns>
        private string GetLinkedValueExpression(string linkedTextPrefix)
        {
            if (swActiveDocument == null)
            {
                return string.Empty;
            }

            if (!string.IsNullOrEmpty(activeConfigurationName))
            {
                linkedTextPrefix += "@@" + activeConfigurationName;
            }

            // linkTextPrefix += "@" + Path.GetFileNameWithoutExtension(swModelDoc.GetTitle()) + GetExtension();
            linkedTextPrefix += "@" + swActiveDocument.GetTitle();

            string ext = Path.GetExtension(linkedTextPrefix).ToUpper();
            if (string.IsNullOrEmpty(ext) || !ext.StartsWith(".SLD"))
            {
                linkedTextPrefix += GetExtension();
            }

            return $"\"{linkedTextPrefix}\"";
        }

        /// <summary>
        /// Sets a custom property value within the active document.
        /// </summary>
        /// <param name="value">Value to assign to the custom property.</param>
        /// <param name="customPropertyName">Name of the custom property.</param>
        /// <param name="propertyName">Name of the property in the user interface to change.</param>
        /// <returns>Returns true if the value was different and changed, false otherwise.</returns>
        private bool SetCustomPropertyValue(string value, string customPropertyName, [CallerMemberName] string propertyName = "")
        {
            string currentValue = GetCustomPropertyValue(customPropertyName, false);

            if (value == currentValue)
            {
                return false;
            }

            if (string.IsNullOrEmpty(value))
            {
                swActiveDocument.Extension.CustomPropertyManager[activeConfigurationName].Delete2(customPropertyName);
            }
            else
            {
                swActiveDocument.Extension.CustomPropertyManager[activeConfigurationName].Add3(customPropertyName, (int)swCustomInfoType_e.swCustomInfoText, value, (int)swCustomPropertyAddOption_e.swCustomPropertyDeleteAndAdd);
            }

            NotifyPropertyChanged(propertyName);

            swActiveDocument.SetSaveFlag();

            return true;
        }

        /// <summary>
        /// Sets the default property values based on options.
        /// </summary>
        private void SetDefaultValues()
        {
            if (IsReadOnly)
            {
                return;
            }

            if (string.IsNullOrEmpty(Number) && settings.GetNumberFromReference)
            {
                Number = DrawingReferenceNumber;
            }

            if (string.IsNullOrEmpty(Number) && settings.GenerateNumber)
            {
                Number = SerialNumber.GetSerialNumber();
            }

            if (string.IsNullOrEmpty(Description) && settings.GetDescriptionFromReference)
            {
                Description = DrawingReferenceDescription;
            }

            if (string.IsNullOrEmpty(Material) && settings.LinkMaterial && SolidWorksDocumentType == swDocumentTypes_e.swDocPART)
            {
                IsMaterialLinked = true;
            }

            if (string.IsNullOrEmpty(Material) && SolidWorksDocumentType != swDocumentTypes_e.swDocDRAWING)
            {
                Material = settings.DefaultMaterial;
            }

            if (string.IsNullOrEmpty(Process) && SolidWorksDocumentType != swDocumentTypes_e.swDocDRAWING)
            {
                Process = settings.DefaultProcess;
            }

            if (string.IsNullOrEmpty(Finish) && SolidWorksDocumentType != swDocumentTypes_e.swDocDRAWING)
            {
                Finish = settings.DefaultFinish;
            }

            if (string.IsNullOrEmpty(Weight) && settings.LinkWeight && SolidWorksDocumentType != swDocumentTypes_e.swDocDRAWING)
            {
                IsWeightLinked = true;
            }

            if (string.IsNullOrEmpty(Vendor) && SolidWorksDocumentType != swDocumentTypes_e.swDocDRAWING)
            {
                Vendor = settings.DefaultVendor;
            }

            if (string.IsNullOrEmpty(Cost) && settings.LinkCost && SolidWorksDocumentType != swDocumentTypes_e.swDocDRAWING)
            {
                IsCostLinked = true;
            }

            // set the unit of measure in a drawing
            if (DocumentType == (int)swDocumentTypes_e.swDocDRAWING)
            {
                SetCustomPropertyValue(GetUnitOfMeasure(), UNITOFMEASURE, string.Empty);
            }

            // The following properties can be turned off if PDM is in use
            if (!settings.EnablePDMProperites)
            {
                return;
            }

            if (string.IsNullOrEmpty(CreatedBy))
            {
                CreatedBy = settings.DefaultUser;
            }

            if (string.IsNullOrEmpty(DateCreated) && settings.SetDateCreated)
            {
                DateCreated = DateTime.Now.ToString("d");
            }

            if (string.IsNullOrEmpty(Revision) && settings.GetRevisionFromReference)
            {
                Revision = DrawingReferenceRevision;
            }

            if (string.IsNullOrEmpty(Status) && settings.GetStatusFromReference)
            {
                Status = DrawingReferenceStatus;
            }

            if (string.IsNullOrEmpty(Status))
            {
                Status = settings.DefaultStatus;
            }

            if (string.IsNullOrEmpty(Project) && settings.GetProjectFromReference)
            {
                Project = DrawingReferenceProject;
            }

            if (string.IsNullOrEmpty(Customer) && settings.GetCustomerFromReference)
            {
                Customer = DrawingReferenceCustomer;
            }

            if (string.IsNullOrEmpty(Customer))
            {
                Customer = settings.DefaultCustomer;
            }
        }

        /// <summary>
        /// Updates the Property values of a Drawing based on it's referenced document.
        /// </summary>
        private void UpdateValuesFromReference()
        {
            GetDrawingReference();

            Number = DrawingReferenceNumber;
            Description = DrawingReferenceDescription;

            if (!settings.EnablePDMProperites)
            {
                return;
            }

            Revision = DrawingReferenceRevision;
            Status = DrawingReferenceStatus;
            Project = DrawingReferenceProject;
            Customer = DrawingReferenceCustomer;
        }

        /// <summary>
        /// Attached notification handlers to the <see cref="swActiveDocument"/> for specific SolidWorks events.
        /// </summary>
        private void AddHandlers()
        {
            switch (SolidWorksDocumentType)
            {
                case swDocumentTypes_e.swDocPART:
                    PartDoc swPartDoc = (PartDoc)swActiveDocument;

                    swPartDoc.DestroyNotify2 += DocumentDestroyedNotification;
                    swPartDoc.AddItemNotify += ItemAddedNotification;
                    swPartDoc.DeleteItemNotify += ItemDeletedNotification;
                    swPartDoc.RenameItemNotify += ItemRenamedNotification;
                    swPartDoc.ActiveConfigChangePostNotify += ConfigurationChangedNotification;
                    swPartDoc.FileSavePostNotify += FileSavedNotification;
                    swPartDoc.ChangeCustomPropertyNotify += CustomPropertyChangedNotification;
                    swPartDoc.AddCustomPropertyNotify += CustomPropertyAddedOrDeletedNotification;
                    swPartDoc.DeleteCustomPropertyNotify += CustomPropertyAddedOrDeletedNotification;
                    swPartDoc.UnitsChangeNotify += UnitsChangedNotification;
                    swPartDoc.RegenPostNotify2 += DocumentRegenNotification;

                    break;
                case swDocumentTypes_e.swDocASSEMBLY:
                    AssemblyDoc swAssemblyDoc = (AssemblyDoc)swActiveDocument;

                    swAssemblyDoc.DestroyNotify2 += DocumentDestroyedNotification;
                    swAssemblyDoc.AddItemNotify += ItemAddedNotification;
                    swAssemblyDoc.DeleteItemNotify += ItemDeletedNotification;
                    swAssemblyDoc.RenameItemNotify += ItemRenamedNotification;
                    swAssemblyDoc.ActiveConfigChangePostNotify += ConfigurationChangedNotification;
                    swAssemblyDoc.FileSavePostNotify += FileSavedNotification;
                    swAssemblyDoc.ChangeCustomPropertyNotify += CustomPropertyChangedNotification;
                    swAssemblyDoc.AddCustomPropertyNotify += CustomPropertyAddedOrDeletedNotification;
                    swAssemblyDoc.DeleteCustomPropertyNotify += CustomPropertyAddedOrDeletedNotification;
                    swAssemblyDoc.UnitsChangeNotify += UnitsChangedNotification;
                    swAssemblyDoc.RegenPostNotify2 += DocumentRegenNotification;

                    break;
                case swDocumentTypes_e.swDocDRAWING:
                    DrawingDoc swDrawingDoc = (DrawingDoc)swActiveDocument;

                    swDrawingDoc.DestroyNotify2 += DocumentDestroyedNotification;
                    swDrawingDoc.AddItemNotify += ItemAddedNotification;
                    swDrawingDoc.FileSavePostNotify += FileSavedNotification;
                    swDrawingDoc.ChangeCustomPropertyNotify += CustomPropertyChangedNotification;
                    swDrawingDoc.AddCustomPropertyNotify += CustomPropertyAddedOrDeletedNotification;
                    swDrawingDoc.DeleteCustomPropertyNotify += CustomPropertyAddedOrDeletedNotification;
                    swDrawingDoc.UnitsChangeNotify += UnitsChangedNotification;

                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Removes notification handlers from the <see cref="swActiveDocument"/> for specific SolidWorks events.
        /// </summary>
        private void RemoveHandlers()
        {
            switch (SolidWorksDocumentType)
            {
                case swDocumentTypes_e.swDocPART:
                    PartDoc swPartDoc = (PartDoc)swActiveDocument;

                    swPartDoc.DestroyNotify2 -= DocumentDestroyedNotification;
                    swPartDoc.AddItemNotify -= ItemAddedNotification;
                    swPartDoc.DeleteItemNotify -= ItemDeletedNotification;
                    swPartDoc.RenameItemNotify -= ItemRenamedNotification;
                    swPartDoc.ActiveConfigChangeNotify -= ConfigurationChangedNotification;
                    swPartDoc.FileSavePostNotify -= FileSavedNotification;
                    swPartDoc.ChangeCustomPropertyNotify -= CustomPropertyChangedNotification;
                    swPartDoc.AddCustomPropertyNotify -= CustomPropertyAddedOrDeletedNotification;
                    swPartDoc.DeleteCustomPropertyNotify -= CustomPropertyAddedOrDeletedNotification;
                    swPartDoc.UnitsChangeNotify -= UnitsChangedNotification;
                    swPartDoc.RegenPostNotify2 -= DocumentRegenNotification;

                    break;
                case swDocumentTypes_e.swDocASSEMBLY:
                    AssemblyDoc swAssemblyDoc = (AssemblyDoc)swActiveDocument;

                    swAssemblyDoc.DestroyNotify2 -= DocumentDestroyedNotification;
                    swAssemblyDoc.AddItemNotify -= ItemAddedNotification;
                    swAssemblyDoc.DeleteItemNotify -= ItemDeletedNotification;
                    swAssemblyDoc.RenameItemNotify -= ItemRenamedNotification;
                    swAssemblyDoc.ActiveConfigChangePostNotify -= ConfigurationChangedNotification;
                    swAssemblyDoc.FileSavePostNotify -= FileSavedNotification;
                    swAssemblyDoc.ChangeCustomPropertyNotify -= CustomPropertyChangedNotification;
                    swAssemblyDoc.AddCustomPropertyNotify -= CustomPropertyAddedOrDeletedNotification;
                    swAssemblyDoc.DeleteCustomPropertyNotify -= CustomPropertyAddedOrDeletedNotification;
                    swAssemblyDoc.UnitsChangeNotify -= UnitsChangedNotification;
                    swAssemblyDoc.RegenPostNotify2 -= DocumentRegenNotification;

                    break;
                case swDocumentTypes_e.swDocDRAWING:
                    DrawingDoc swDrawingDoc = (DrawingDoc)swActiveDocument;

                    swDrawingDoc.DestroyNotify2 -= DocumentDestroyedNotification;
                    swDrawingDoc.AddItemNotify -= ItemAddedNotification;
                    swDrawingDoc.FileSavePostNotify -= FileSavedNotification;
                    swDrawingDoc.ChangeCustomPropertyNotify -= CustomPropertyChangedNotification;
                    swDrawingDoc.AddCustomPropertyNotify -= CustomPropertyAddedOrDeletedNotification;
                    swDrawingDoc.DeleteCustomPropertyNotify -= CustomPropertyAddedOrDeletedNotification;
                    swDrawingDoc.UnitsChangeNotify -= UnitsChangedNotification;

                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Event handler for ActiveModelDocChangeNotify.
        /// </summary>
        /// <returns>1 if successful, 0 if failed.</returns>
        private int ActiveModelDocChangedNotification()
        {
            SwModelDoc = (ModelDoc2)swApp.ActiveDoc;
            return 1;
        }

        /// <summary>
        /// Event handler for ActiveConfigChangePostNotify.
        /// </summary>
        /// <returns>1 if successful, 0 if failed.</returns>
        private int ConfigurationChangedNotification()
        {
            if (settings.SwitchConfigurationsAutomatically)
            {
                ActiveConfigurationName = swActiveDocument.ConfigurationManager.ActiveConfiguration.Name;
            }

            return 1;
        }

        /// <summary>
        /// Event handler for AddCustomPropertyNotify and DeleteCustomPropertyNotify.
        /// </summary>
        /// <param name="propertyName">Name of the custom property being added or deleted.</param>
        /// <param name="configuration">Configuration where the custom property is being added or deleted.</param>
        /// <param name="value">The value of the custom property.</param>
        /// <param name="valueType">Type of value of the custom property.</param>
        /// <returns>1 if successful, 0 if failed.</returns>
        private int CustomPropertyAddedOrDeletedNotification(string propertyName, string configuration, string value, int valueType)
        {
            NotifyPropertyChanged(propertyName.Replace(" ", string.Empty));

            return 1;
        }

        /// <summary>
        /// Event handler for ChangeCustomPropertyNotify.
        /// </summary>
        /// <param name="propertyName">Name of the custom property changing.</param>
        /// <param name="configuration">Configuration where the custom property is changing.</param>
        /// <param name="oldValue">Old value of the custom property.</param>
        /// <param name="newValue">New value of the custom property.</param>
        /// <param name="valueType">Type of value of the custom property.</param>
        /// <returns>1 if successful, 0 if failed.</returns>
        private int CustomPropertyChangedNotification(string propertyName, string configuration, string oldValue, string newValue, int valueType)
        {
            NotifyPropertyChanged(propertyName.Replace(" ", string.Empty));

            return 1;
        }

        /// <summary>
        /// Event handler for DestroyNotify2.
        /// </summary>
        /// <param name="typeDestroyed">Specifies if when drawing views are destroyed if they are deleted (0) or hidden(1).</param>
        /// <returns>1 if successful, 0 if failed.</returns>
        private int DocumentDestroyedNotification(int typeDestroyed)
        {
            RemoveHandlers();
            SwModelDoc = null;
            swReferenceDocument = null;

            return 1;
        }

        /// <summary>
        /// Event handler for RegenPostNotify2.
        /// </summary>
        /// <param name="stopFeature">If a rollback, the feature immediately after the rollback bar, otherwise null.</param>
        /// <returns>1 if successful, 0 if failed.</returns>
        private int DocumentRegenNotification(object stopFeature)
        {
            NotifyPropertyChanged(nameof(Weight));
            NotifyPropertyChanged(nameof(Material));
            NotifyPropertyChanged(nameof(Cost));
            NotifyPropertyChanged(nameof(IsReadOnly));

            return 1;
        }

        /// <summary>
        /// Event handler for FileSavePostNotify.
        /// </summary>
        /// <param name="saveType">Type of save (Save, SaveAs, SaveAsCopy or SaveAsCopyAndOpen).</param>
        /// <param name="fileName">Saved file name.</param>
        /// <returns>1 if successful, 0 if failed.</returns>
        private int FileSavedNotification(int saveType, string fileName)
        {
            NotifyPropertyChanged(nameof(DocumentTitle));

            return 1;
        }

        /// <summary>
        /// Event handler for AddItemNotify.
        /// </summary>
        /// <param name="entityType">Type of <see cref="swNotifyEntityType_e"/> being added.</param>
        /// <param name="itemName">Name of new item.</param>
        /// <returns>1 if successful, 0 if failed.</returns>
        private int ItemAddedNotification(int entityType, string itemName)
        {
            if (entityType == (int)swNotifyEntityType_e.swNotifyConfiguration || entityType == (int)swNotifyEntityType_e.swNotifyDerivedConfiguration)
            {
                AddConfigurationToList(itemName);

                if (settings.DeleteNumberOnNewConfiguration)
                {
                    swActiveDocument.Extension.CustomPropertyManager[itemName].Delete2(NUMBER);
                }

                if (settings.SwitchConfigurationsAutomatically)
                {
                    ActiveConfigurationName = itemName;
                }
            }
            else if (entityType == (int)swNotifyEntityType_e.swNotifyDrawingView && swReferenceDocument == null)
            {
                GetDrawingReference();
                if (swReferenceDocument != null)
                {
                    SetDefaultValues();
                }
            }

            return 1;
        }

        /// <summary>
        /// Event handler for DeleteItemNotify.
        /// </summary>
        /// <param name="entityType">Type of <see cref="swNotifyEntityType_e"/> being deleted.</param>
        /// <param name="itemName">Name of the deleted item.</param>
        /// <returns>1 if successful, 0 if failed.</returns>
        private int ItemDeletedNotification(int entityType, string itemName)
        {
            if (entityType == (int)swNotifyEntityType_e.swNotifyConfiguration || entityType == (int)swNotifyEntityType_e.swNotifyDerivedConfiguration)
            {
                if (itemName == activeConfigurationName)
                {
                    ActiveConfigurationName = DOCUMENTPROPERTIES;
                }

                configurationNames.Remove(itemName);
            }

            return 1;
        }

        /// <summary>
        /// Event handler for RenameItemNotify.
        /// </summary>
        /// <param name="entityType">Type of <see cref="swNotifyEntityType_e"/> being renamed.</param>
        /// <param name="oldName">Previous item name.</param>
        /// <param name="newName">New item name.</param>
        /// <returns>1 if successful, 0 if failed.</returns>
        private int ItemRenamedNotification(int entityType, string oldName, string newName)
        {
            if (entityType == (int)swNotifyEntityType_e.swNotifyConfiguration || entityType == (int)swNotifyEntityType_e.swNotifyDerivedConfiguration)
            {
                AddConfigurationToList(newName);
                if (oldName == activeConfigurationName)
                {
                    ActiveConfigurationName = newName;
                }

                configurationNames.Remove(oldName);
            }

            return 1;
        }

        /// <summary>
        /// Event handler for UnitsChangeNotify.
        /// </summary>
        /// <returns>1 if successful, 0 if failed.</returns>
        private int UnitsChangedNotification()
        {
            switch ((swDocumentTypes_e)DocumentType)
            {
                case swDocumentTypes_e.swDocPART:
                case swDocumentTypes_e.swDocASSEMBLY:
                    if (GetCustomPropertyValue(WEIGHT).Contains(GetLinkedValueExpression(LINKEDWEIGHT)))
                    {
                        IsWeightLinked = true;
                    }

                    break;
                case swDocumentTypes_e.swDocDRAWING:
                    SetCustomPropertyValue(GetUnitOfMeasure(), UNITOFMEASURE, string.Empty);
                    break;
            }

            return 1;
        }

        /// <summary>
        /// Adds a new configuration name to the list of configurations.
        /// </summary>
        /// <param name="configurationName">New configuration name to add to list.</param>
        private void AddConfigurationToList(string configurationName)
        {
            int i = 1;

            while (i < configurationNames.Count && string.Compare(configurationNames[i], configurationName) < 0)
            {
                i++;
            }

            configurationNames.Insert(i, configurationName);
        }

        /// <summary>
        /// Gets the document referenced by a Drawing document.
        /// </summary>
        private void GetDrawingReference()
        {
            if (swReferenceDocument != null)
            {
                return;
            }

            DrawingDoc swDrawingDoc = (DrawingDoc)swActiveDocument;
            Sheet swSheet = swDrawingDoc.GetCurrentSheet();
            View swView = swDrawingDoc.GetFirstView();

            while (swView != null)
            {
                if (swView.Name == swSheet.CustomPropertyView && swView.ReferencedDocument != null)
                {
                    GetDrawingReferenceFromView(swView);
                    return;
                }

                swView = swView.GetNextView();
            }

            swView = swDrawingDoc.GetFirstView();

            while (swView != null)
            {
                if (swView.ReferencedDocument != null)
                {
                    GetDrawingReferenceFromView(swView);
                    return;
                }

                swView = swView.GetNextView();
            }
        }

        /// <summary>
        /// Gets the drawing reference from a drawing view.
        /// </summary>
        /// <param name="swView">View to get the reference from.</param>
        private void GetDrawingReferenceFromView(View swView)
        {
            swReferenceDocument = swView.ReferencedDocument;
            childConfigurationName = swView.ReferencedConfiguration;
            NotifyAllPropertiesChanged();
        }

        /// <summary>
        /// Gets the file extenstion associated with the document type.
        /// </summary>
        /// <returns>A string with a file extension.</returns>
        private string GetExtension()
        {
            switch (SolidWorksDocumentType)
            {
                case swDocumentTypes_e.swDocPART: return ".SLDPRT";
                case swDocumentTypes_e.swDocASSEMBLY: return ".SLDASM";
                case swDocumentTypes_e.swDocDRAWING: return ".SLDDRW";
                default: return "UNKNOWN FILE";
            }
        }

        /// <summary>
        /// Gets a string that displays the standard mass units.
        /// </summary>
        /// <returns>A string describing the unit of mass.</returns>
        private string GetMassSuffix()
        {
            if (swActiveDocument == null)
            {
                return string.Empty;
            }

            switch ((swUnitsMassPropMass_e)swActiveDocument.Extension.GetUserPreferenceInteger((int)swUserPreferenceIntegerValue_e.swUnitsMassPropMass, (int)swUserPreferenceOption_e.swDetailingNoOptionSpecified))
            {
                case swUnitsMassPropMass_e.swUnitsMassPropMass_Grams: return "g.";
                case swUnitsMassPropMass_e.swUnitsMassPropMass_Kilograms: return "kg.";
                case swUnitsMassPropMass_e.swUnitsMassPropMass_Milligrams: return "mg.";
                case swUnitsMassPropMass_e.swUnitsMassPropMass_Pounds: return "lbs.";
                default: return string.Empty;
            }
        }

        /// <summary>
        /// Gets a human readable string for the units the document is using.
        /// </summary>
        /// <returns>String displaying the units in use.</returns>
        private string GetUnitOfMeasure()
        {
            if (swActiveDocument == null)
            {
                return string.Empty;
            }

            switch ((swLengthUnit_e)swActiveDocument.Extension.GetUserPreferenceInteger((int)swUserPreferenceIntegerValue_e.swUnitsLinear, (int)swUserPreferenceOption_e.swDetailingNoOptionSpecified))
            {
                case swLengthUnit_e.swMM: return "Millimeters";
                case swLengthUnit_e.swCM: return "Centimeters";
                case swLengthUnit_e.swMETER: return "Meters";
                case swLengthUnit_e.swINCHES: return "Inches";
                case swLengthUnit_e.swFEET: return "Feet";
                case swLengthUnit_e.swFEETINCHES: return "Feet & Inches";
                case swLengthUnit_e.swANGSTROM: return "Angstroms";
                case swLengthUnit_e.swNANOMETER: return "Nanometers";
                case swLengthUnit_e.swMICRON: return "Microns";
                case swLengthUnit_e.swMIL: return "Mils";
                case swLengthUnit_e.swUIN: return "Microinches";
                default: return string.Empty;
            }
        }

        /// <summary>
        /// Renames the configuration to match the Number property.
        /// </summary>
        private void RenameConfiguration()
        {
            Configuration swConfig = swActiveDocument.GetConfigurationByName(activeConfigurationName);
            if (swConfig == null)
            {
                return;
            }

            if (Keyboard.Modifiers == ModifierKeys.None)
            {
                swConfig.Name = Number;
                swConfig.BOMPartNoSource = (int)swBOMPartNumberSource_e.swBOMPartNumber_ConfigurationName;
                swConfig.UseAlternateNameInBOM = false;
                NotifyAllPropertiesChanged();
            }
            else
            {
                swConfig.BOMPartNoSource = (int)swBOMPartNumberSource_e.swBOMPartNumber_UserSpecified;
                swConfig.AlternateName = Number;
                swConfig.UseAlternateNameInBOM = true;
            }
        }

        /// <summary>
        /// Renames the configuration description to match the Description property.
        /// </summary>
        private void RenameConfigurationDescription()
        {
            Configuration swConfig = swActiveDocument.GetConfigurationByName(activeConfigurationName);
            if (swConfig is null)
            {
                return;
            }

            swConfig.Description = Description;
            NotifyPropertyChanged(nameof(CanChangeConfigurationDescription));
        }

        /// <summary>
        /// Toggles whether the active document changing raises notification.
        /// </summary>
        /// <param name="toggle">True if change notification should be monitored, false otherwise.</param>
        private void ToggleDocChangeNotification(bool toggle)
        {
            if (toggle)
            {
                swApp.ActiveModelDocChangeNotify += ActiveModelDocChangedNotification;
                ActiveModelDocChangedNotification();
            }
            else
            {
                SwModelDoc = null;
                swApp.ActiveModelDocChangeNotify -= ActiveModelDocChangedNotification;
            }
        }

        /// <summary>
        /// Shows the options dialog box.
        /// </summary>
        /// <param name="parameter">A string specifying which tab to activate.</param>
        private void ShowOptions(object parameter)
        {
            SettingsView view = new SettingsView(ref settings, (string)parameter);
            view.ShowDialog();
        }
    }
}
