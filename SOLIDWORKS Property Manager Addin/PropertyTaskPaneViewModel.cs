using BaseObjects;
using NumberGenerator;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace SOLIDWORKS_Property_Manager_Addin
{
    public class PropertyTaskPaneViewModel : NotifyableObject
    {

        #region Constructors

        public PropertyTaskPaneViewModel()
        {
            if (Properties.Settings.Default.ActiveProperties) EnableDocChangeNotification();
        }

        #endregion

        #region Fields

        const string DOCUMENTPROPERTIES = "Document Properties";

        ModelDoc2 swChildDoc;
        string childConfigurationName;

        #endregion

        #region Properties

        string activeConfigurationName;
        public string ActiveConfigurationName
        {
            get { return activeConfigurationName == "" ? DOCUMENTPROPERTIES : activeConfigurationName; }
            set
            {
                if (value == DOCUMENTPROPERTIES) value = "";
                activeConfigurationName = value;

                if (!string.IsNullOrEmpty(activeConfigurationName) && Properties.Settings.Default.SwitchConfigurationsAutomatically && swModelDoc.ConfigurationManager.ActiveConfiguration.Name != activeConfigurationName) swModelDoc.ShowConfiguration2(activeConfigurationName);

                NotifyAllPropertiesChanged();

                if (SolidWorksType != swDocumentTypes_e.swDocDRAWING || swChildDoc != null) SetDefaultValues();
            }
        }

        public bool ConfigurationIsRenamable
        {
            get
            {
                if (string.IsNullOrEmpty(activeConfigurationName)) return false;

                Configuration swConfig = swModelDoc.GetConfigurationByName(activeConfigurationName);
                if (swConfig == null) return false;

                return swConfig.Name != Number;
            }
        }

        public bool ConfigurationIsSwitchable
        {
            get
            {
                if (swModelDoc == null || string.IsNullOrEmpty(activeConfigurationName)) return false;
                return activeConfigurationName != swModelDoc.ConfigurationManager.ActiveConfiguration.Name;
            }
        }

        ObservableCollection<string> configurationNames;
        public ObservableCollection<string> ConfigurationNames
        {
            get { return configurationNames; }
            set { SetValue(value, ref configurationNames); }
        }

        public bool DescriptionIsRenamable
        {
            get
            {
                if (string.IsNullOrEmpty(activeConfigurationName)) return false;

                Configuration swConfig = swModelDoc.GetConfigurationByName(activeConfigurationName);
                if (swConfig == null) return false;

                return swConfig.Description != Description;
            }
        }

        public string DocumentTitle
        {
            get { return swModelDoc == null ? "No Document Loaded" : swModelDoc.GetTitle(); }
            private set
            {
                swModelDoc.SetTitle2(value);
                swModelDoc.SetSaveFlag();
                NotifyPropertyChanged(nameof(DocumentTitle));
            }
        }

        public int DocumentType
        {
            get { return swModelDoc == null ? 0 : swModelDoc.GetType(); }
        }

        public bool IsEnabled
        {
            get { return Properties.Settings.Default.ActiveProperties; }
            set
            {
                if (value != Properties.Settings.Default.ActiveProperties)
                {
                    Properties.Settings.Default.ActiveProperties = value;
                    NotifyPropertyChanged();

                    if (value)
                    {
                        EnableDocChangeNotification();
                    }
                    else
                    {
                        DisableDocChangeNotification();
                    }

                    Properties.Settings.Default.Save();
                }
            }
        }

        public bool IsActiveConfiguration
        {
            get
            {
                if (swModelDoc == null || SolidWorksType == swDocumentTypes_e.swDocDRAWING || SolidWorksType == swDocumentTypes_e.swDocNONE) return true;
                return activeConfigurationName == swModelDoc.ConfigurationManager.ActiveConfiguration.Name;
            }
        }

        public bool IsReadOnly
        {
            get { return swModelDoc != null ? swModelDoc.IsOpenedReadOnly() : true; }
        }

        public swDocumentTypes_e SolidWorksType
        {
            get { return (swDocumentTypes_e)swModelDoc.GetType(); }
        }

        ModelDoc2 swModelDoc;
        ModelDoc2 SwModelDoc
        {
            set
            {
                if (swModelDoc != null) RemoveHandlers();

                swChildDoc = null;
                swModelDoc = value;

                NotifyPropertyChanged(nameof(DocumentType));
                NotifyPropertyChanged(nameof(DocumentTitle));
                NotifyPropertyChanged(nameof(IsReadOnly));

                if (swModelDoc == null) return;

                AddHandlers();

                ConfigurationNames = new ObservableCollection<string>() { DOCUMENTPROPERTIES };

                if (SolidWorksType == swDocumentTypes_e.swDocDRAWING)
                {
                    GetDrawingReference();
                    ActiveConfigurationName = DOCUMENTPROPERTIES;
                }
                else
                {
                    foreach (string configurationName in swModelDoc.GetConfigurationNames())
                    {
                        ConfigurationNames.Add(configurationName);
                    }

                    if (Properties.Settings.Default.UseConfigurationSpecific)
                    {
                        ActiveConfigurationName = swModelDoc.ConfigurationManager.ActiveConfiguration.Name;
                    }
                    else
                    {
                        ActiveConfigurationName = DOCUMENTPROPERTIES;
                    }
                }
            }
        }

        #endregion

        #region SolidWorks Custom Properties

        public string Number
        {
            get { return GetCustomPropertyValue(PropertyNames.NUMBER); }
            set
            {
                SetCustomPropertyValue(value, PropertyNames.NUMBER);
                NotifyPropertyChanged(nameof(ConfigurationIsRenamable));
                NotifyPropertyChanged(nameof(ChildNumberExists));

                if (Properties.Settings.Default.RenameDocumentToNumber && string.IsNullOrEmpty(activeConfigurationName)) DocumentTitle = value;
                if (Properties.Settings.Default.RenameDocumentToNumberDescription && string.IsNullOrEmpty(activeConfigurationName)) DocumentTitle = string.Format("{0} - {1}", value, Description);
            }

        }

        public string ChildNumber
        {
            get { return GetCustomPropertyValueFromReference(PropertyNames.NUMBER); }
        }

        public bool ChildNumberExists
        {
            get { return !string.IsNullOrEmpty(ChildNumber) && ChildNumber != Number; }
        }

        public string Description
        {
            get { return GetCustomPropertyValue(PropertyNames.DESCRIPTION); }
            set
            {
                SetCustomPropertyValue(value, PropertyNames.DESCRIPTION);
                NotifyPropertyChanged(nameof(DescriptionIsRenamable));
                NotifyPropertyChanged(nameof(ChildDescriptionExists));

                if (Properties.Settings.Default.RenameDocumentToDescripion && string.IsNullOrEmpty(activeConfigurationName)) DocumentTitle = value;
                if (Properties.Settings.Default.RenameDocumentToNumberDescription && string.IsNullOrEmpty(activeConfigurationName)) DocumentTitle = string.Format("{0} - {1}", Number, value);
            }
        }

        public string ChildDescription
        {
            get { return GetCustomPropertyValueFromReference(PropertyNames.DESCRIPTION); }
        }

        public bool ChildDescriptionExists
        {
            get { return !string.IsNullOrEmpty(ChildDescription) && ChildDescription != Description; }
        }

        public string Material
        {
            get { return GetCustomPropertyValue(PropertyNames.MATERIAL, true); }
            set { if (SetCustomPropertyValue(value, PropertyNames.MATERIAL)) NotifyPropertyChanged(nameof(IsMaterialLinked)); }
        }

        public bool IsMaterialLinked
        {
            get { return GetCustomPropertyValue(PropertyNames.MATERIAL) == GetLinkedValueExpression(PropertyNames.LINKEDMATERIAL); }
            set
            {
                if (value != IsMaterialLinked)
                {
                    if (value)
                    {
                        Material = GetLinkedValueExpression(PropertyNames.LINKEDMATERIAL);
                    }
                    else
                    {
                        Material = Material;
                    }
                }
            }
        }

        public string Process
        {
            get { return GetCustomPropertyValue(PropertyNames.PROCESS); }
            set { SetCustomPropertyValue(value, PropertyNames.PROCESS); }
        }

        public string Finish
        {
            get { return GetCustomPropertyValue(PropertyNames.FINISH); }
            set { SetCustomPropertyValue(value, PropertyNames.FINISH); }
        }

        public string Weight
        {
            get { return GetCustomPropertyValue(PropertyNames.WEIGHT, true); }
            set { if (SetCustomPropertyValue(value, PropertyNames.WEIGHT)) NotifyPropertyChanged(nameof(IsWeightLinked)); }
        }

        public bool IsWeightLinked
        {
            get { return GetCustomPropertyValue(PropertyNames.WEIGHT) == string.Format("{0} {1}", GetLinkedValueExpression(PropertyNames.LINKEDWEIGHT), GetMassSuffix()); }
            set
            {
                if (value)
                {
                    Weight = string.Format("{0} {1}", GetLinkedValueExpression(PropertyNames.LINKEDWEIGHT), GetMassSuffix());
                }
                else
                {
                    Weight = Weight;
                }
                NotifyPropertyChanged();
            }
        }

        public string Vendor
        {
            get { return GetCustomPropertyValue(PropertyNames.VENDOR); }
            set { SetCustomPropertyValue(value, PropertyNames.VENDOR); }
        }

        public string VendorNumber
        {
            get { return GetCustomPropertyValue(PropertyNames.VENDORNUMBER); }
            set { SetCustomPropertyValue(value, PropertyNames.VENDORNUMBER); }
        }

        public string Cost
        {
            get { return GetCustomPropertyValue(PropertyNames.COST, true); }
            set { if (SetCustomPropertyValue(value, PropertyNames.COST)) NotifyPropertyChanged(nameof(IsCostLinked)); }
        }

        public bool IsCostLinked
        {
            get { return GetCustomPropertyValue(PropertyNames.COST) == GetLinkedValueExpression(PropertyNames.LINKEDCOST); }
            set
            {
                if (value != IsCostLinked)
                {
                    if (value)
                    {
                        Cost = GetLinkedValueExpression(PropertyNames.LINKEDCOST);
                    }
                    else
                    {
                        Cost = Cost;
                    }
                }
            }
        }

        public string CreatedBy
        {
            get { return GetCustomPropertyValue(PropertyNames.CREATEDBY); }
            set { SetCustomPropertyValue(value, PropertyNames.CREATEDBY); }
        }

        public string DateCreated
        {
            get { return GetCustomPropertyValue(PropertyNames.DATECREATED); }
            set { SetCustomPropertyValue(value, PropertyNames.DATECREATED); }
        }

        public string ApprovedBy
        {
            get { return GetCustomPropertyValue(PropertyNames.APPROVEDBY); }
            set { SetCustomPropertyValue(value, PropertyNames.APPROVEDBY); }
        }

        public string DateApproved
        {
            get { return GetCustomPropertyValue(PropertyNames.DATEAPPROVED); }
            set { SetCustomPropertyValue(value, PropertyNames.DATEAPPROVED); }
        }

        public string Revision
        {
            get { return GetCustomPropertyValue(PropertyNames.REVISION); }
            set { if (SetCustomPropertyValue(value, PropertyNames.REVISION)) NotifyPropertyChanged(nameof(ChildRevisionExists)); }
        }

        public string ChildRevision
        {
            get { return swChildDoc == null ? string.Empty : GetCustomPropertyValueFromReference(PropertyNames.REVISION); }
        }

        public bool ChildRevisionExists
        {
            get { return !string.IsNullOrEmpty(ChildRevision) && ChildRevision != Revision; }
        }

        public string Status
        {
            get { return GetCustomPropertyValue(PropertyNames.STATUS); }
            set { if (SetCustomPropertyValue(value, PropertyNames.STATUS)) NotifyPropertyChanged(nameof(ChildStatusExists)); }
        }

        public string ChildStatus
        {
            get { return swChildDoc == null ? string.Empty : GetCustomPropertyValueFromReference(PropertyNames.STATUS); }
        }

        public bool ChildStatusExists
        {
            get { return !string.IsNullOrEmpty(ChildStatus) && ChildStatus != Status; }
        }

        public string Project
        {
            get { return GetCustomPropertyValue(PropertyNames.PROJECT); }
            set { if (SetCustomPropertyValue(value, PropertyNames.PROJECT)) NotifyPropertyChanged(nameof(ChildProjectExists)); }
        }

        public string ChildProject
        {
            get { return GetCustomPropertyValueFromReference(PropertyNames.PROJECT); }
        }

        public bool ChildProjectExists
        {
            get { return !string.IsNullOrEmpty(ChildProject) && ChildProject != Project; }
        }

        public string Customer
        {
            get { return GetCustomPropertyValue(PropertyNames.CUSTOMER); }
            set { if (SetCustomPropertyValue(value, PropertyNames.CUSTOMER)) NotifyPropertyChanged(nameof(ChildCustomerExists)); }
        }

        public string ChildCustomer
        {
            get { return GetCustomPropertyValueFromReference(PropertyNames.CUSTOMER); }
        }

        public bool ChildCustomerExists
        {
            get { return !string.IsNullOrEmpty(ChildCustomer) && ChildCustomer != Customer; }
        }

        #endregion

        #region Commands

        DelegateCommand activateConfigurationCommand;
        public DelegateCommand ActivateConfigurationCommand { get { return activateConfigurationCommand ?? (activateConfigurationCommand = new DelegateCommand(() => swModelDoc.ShowConfiguration2(activeConfigurationName))); } }

        DelegateCommand showConfigurationPropertiesCommand;
        public DelegateCommand ShowConfigurationPropertiesCommand { get { return showConfigurationPropertiesCommand ?? (showConfigurationPropertiesCommand = new DelegateCommand(() => ActiveConfigurationName = swModelDoc.ConfigurationManager.ActiveConfiguration.Name)); } }

        DelegateCommand renameConfigurationCommand;
        public DelegateCommand RenameConfigurationCommand { get { return renameConfigurationCommand ?? (renameConfigurationCommand = new DelegateCommand(RenameConfiguration)); } }

        DelegateCommand copyPartNumberCommand;
        public DelegateCommand CopyPartNumberCommand { get { return copyPartNumberCommand ?? (copyPartNumberCommand = new DelegateCommand(() => Clipboard.SetText(Number))); } }

        DelegateCommand generateNumberCommand;
        public DelegateCommand GenerateNumberCommand { get { return generateNumberCommand ?? (generateNumberCommand = new DelegateCommand(() => Number = SerialNumberGenerator.GetSerialNumberFromSecondOfYear())); } }

        DelegateCommand simpleNumberCommand;
        public DelegateCommand SimpleNumberCommand { get { return simpleNumberCommand ?? (simpleNumberCommand = new DelegateCommand(() => Clipboard.SetText(SerialNumberGenerator.GetSerialNumberFromSecondOfYear()))); } }

        DelegateCommand getChildNumberCommand;
        public DelegateCommand GetChildNumberCommand { get { return getChildNumberCommand ?? (getChildNumberCommand = new DelegateCommand(() => Number = ChildNumber)); } }

        DelegateCommand getChildDescriptionCommand;
        public DelegateCommand GetChildDescriptionCommand { get { return getChildDescriptionCommand ?? (getChildDescriptionCommand = new DelegateCommand(() => Description = ChildDescription)); } }

        DelegateCommand getChildProjectCommand;
        public DelegateCommand GetChildProjectCommand { get { return getChildProjectCommand ?? (getChildProjectCommand = new DelegateCommand(() => Project = ChildProject)); } }

        DelegateCommand getChildStateCommand;
        public DelegateCommand GetChildStateCommand { get { return getChildStateCommand ?? (getChildStateCommand = new DelegateCommand(() => Status = ChildStatus)); } }

        DelegateCommand getChildCustomerCommand;
        public DelegateCommand GetChildCustomerCommand { get { return getChildCustomerCommand ?? (getChildCustomerCommand = new DelegateCommand(() => Customer = ChildCustomer)); } }

        DelegateCommandParam showOptionsCommand;
        public DelegateCommandParam ShowOptionsCommand { get { return showOptionsCommand ?? (showOptionsCommand = new DelegateCommandParam(ShowOptions)); } }

        DelegateCommand refreshCommand;
        public DelegateCommand RefreshCommand { get { return refreshCommand ?? (refreshCommand = new DelegateCommand(() => NotifyAllPropertiesChanged())); } }

        DelegateCommand getChildPropertiesCommand;
        public DelegateCommand GetChildPropertiesCommand { get { return getChildPropertiesCommand ?? (getChildPropertiesCommand = new DelegateCommand(UpdateValuesFromReference)); } }

        DelegateCommand renameConfigurationDescriptionCommand;
        public DelegateCommand RenameConfigurationDescriptionCommand { get { return renameConfigurationDescriptionCommand ?? (renameConfigurationDescriptionCommand = new DelegateCommand(RenameConfigurationDescription)); } }

        DelegateCommand getChildRevisionCommand;

        public DelegateCommand GetChildRevisionCommand { get { return getChildRevisionCommand ?? (getChildRevisionCommand = new DelegateCommand(() => Revision = ChildRevision)); } }

        #endregion

        #region SolidWorks Property Methods

        private string GetCustomPropertyValue(string customPropertyName, bool getResolvedValue = false)
        {
            if (swModelDoc == null) return string.Empty;

            string value;
            string resolvedValue;
            bool wasResolved;

            //swCustomInfoGetResult_e result = (swCustomInfoGetResult_e)swCustomPropertyManager.Get5(customPropertyName, true, out value, out resolvedValue, out wasResolved);
            swCustomInfoGetResult_e result = (swCustomInfoGetResult_e)swModelDoc.Extension.CustomPropertyManager[activeConfigurationName].Get5(customPropertyName, true, out value, out resolvedValue, out wasResolved);

            if (result == swCustomInfoGetResult_e.swCustomInfoGetResult_NotPresent) return string.Empty;

            if (getResolvedValue)
            {
                return resolvedValue;
            }
            else
            {
                return value;
            }
        }

        private string GetCustomPropertyValueFromReference(string customPropertyName)
        {
            if (swChildDoc == null) return string.Empty;

            string value;
            string resolvedValue;
            bool wasResolved;

            swCustomInfoGetResult_e result = (swCustomInfoGetResult_e)swChildDoc.Extension.CustomPropertyManager[childConfigurationName].Get5(customPropertyName, true, out value, out resolvedValue, out wasResolved);

            if (result == swCustomInfoGetResult_e.swCustomInfoGetResult_NotPresent)
            {
                result = (swCustomInfoGetResult_e)swChildDoc.Extension.CustomPropertyManager[""].Get5(customPropertyName, true, out value, out resolvedValue, out wasResolved);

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

        private string GetLinkedValueExpression(string linkedTextPrefix)
        {
            if (swModelDoc == null) return string.Empty;

            if (!string.IsNullOrEmpty(activeConfigurationName)) linkedTextPrefix += "@@" + activeConfigurationName;

            //linkTextPrefix += "@" + Path.GetFileNameWithoutExtension(swModelDoc.GetTitle()) + GetExtension();
            linkedTextPrefix += "@" + swModelDoc.GetTitle();

            string ext = Path.GetExtension(linkedTextPrefix).ToUpper();
            if (string.IsNullOrEmpty(ext) || !ext.StartsWith(".SLD")) linkedTextPrefix += GetExtension();

            return "\"" + linkedTextPrefix + "\"";
        }

        private bool SetCustomPropertyValue(string value, string customPropertyName, [CallerMemberName] string propertyName = null)
        {
            string currentValue = GetCustomPropertyValue(customPropertyName, false);

            if (value == currentValue) return false;

            if (string.IsNullOrEmpty(value))
            {
                swModelDoc.Extension.CustomPropertyManager[activeConfigurationName].Delete2(customPropertyName);
            }
            else
            {
                swModelDoc.Extension.CustomPropertyManager[activeConfigurationName].Add3(customPropertyName, (int)swCustomInfoType_e.swCustomInfoText, value, (int)swCustomPropertyAddOption_e.swCustomPropertyDeleteAndAdd);
            }

            if (!string.IsNullOrEmpty(propertyName)) NotifyPropertyChanged(propertyName);

            swModelDoc.SetSaveFlag();

            return true;
        }

        private void SetDefaultValues()
        {
            if (IsReadOnly) return;

            if (string.IsNullOrEmpty(Number) && Properties.Settings.Default.GetNumberFromChild) Number = ChildNumber;
            if (string.IsNullOrEmpty(Number) && Properties.Settings.Default.GenerateNewNumber) Number = SerialNumberGenerator.GetSerialNumberFromSecondOfYear();
            if (string.IsNullOrEmpty(Description) && Properties.Settings.Default.GetDescriptionFromChild) Description = ChildDescription;
            if (string.IsNullOrEmpty(Material) && Properties.Settings.Default.LinkMaterial && SolidWorksType == swDocumentTypes_e.swDocPART) IsMaterialLinked = true;
            if (string.IsNullOrEmpty(Material) && SolidWorksType != swDocumentTypes_e.swDocDRAWING) Material = Properties.Settings.Default.DefaultMaterial;

            if (string.IsNullOrEmpty(Process) && SolidWorksType != swDocumentTypes_e.swDocDRAWING) Process = Properties.Settings.Default.DefaultProcess;
            if (string.IsNullOrEmpty(Finish) && SolidWorksType != swDocumentTypes_e.swDocDRAWING) Finish = Properties.Settings.Default.DefaultFinish;

            if (string.IsNullOrEmpty(Weight) && Properties.Settings.Default.LinkWeight && SolidWorksType != swDocumentTypes_e.swDocDRAWING) IsWeightLinked = true;
            if (string.IsNullOrEmpty(Vendor) && SolidWorksType != swDocumentTypes_e.swDocDRAWING) Vendor = Properties.Settings.Default.DefaultVendor;
            if (string.IsNullOrEmpty(Cost) && Properties.Settings.Default.LinkCost && SolidWorksType != swDocumentTypes_e.swDocDRAWING) IsCostLinked = true;

            //set the unit of measure in a drawing
            if (DocumentType == (int)swDocumentTypes_e.swDocDRAWING) SetCustomPropertyValue(GetUnitOfMeasure(), PropertyNames.UNITOFMEASURE, string.Empty);

            //The following properties can be turned off if PDM is in use
            if (Properties.Settings.Default.DisablePDMProperties) return;

            if (string.IsNullOrEmpty(CreatedBy)) CreatedBy = Properties.Settings.Default.DefaultUser;
            if (string.IsNullOrEmpty(DateCreated) && Properties.Settings.Default.SetDateCreated) DateCreated = DateTime.Now.ToString("d");
            if (string.IsNullOrEmpty(Revision) && Properties.Settings.Default.GetRevisionFromChild) Revision = ChildRevision;
            if (string.IsNullOrEmpty(Status) && Properties.Settings.Default.GetStatusFromChild) Status = ChildStatus;
            if (string.IsNullOrEmpty(Status)) Status = Properties.Settings.Default.DefaultStatus;
            if (string.IsNullOrEmpty(Project) && Properties.Settings.Default.GetProjectFromChild) Project = ChildProject;
            if (string.IsNullOrEmpty(Customer) && Properties.Settings.Default.GetCustomerFromChild) Customer = ChildCustomer;
            if (string.IsNullOrEmpty(Customer)) Customer = Properties.Settings.Default.DefaultCustomer;
        }

        private void UpdateValuesFromReference()
        {
            GetDrawingReference();

            Number = ChildNumber;
            Description = ChildDescription;

            if (Properties.Settings.Default.DisablePDMProperties) return;

            Revision = ChildRevision;
            Status = ChildStatus;
            Project = ChildProject;
            Customer = ChildCustomer;
        }

        #endregion

        #region Events

        private void AddHandlers()
        {
            switch (SolidWorksType)
            {
                case swDocumentTypes_e.swDocPART:
                    PartDoc swPartDoc = (PartDoc)swModelDoc;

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
                    AssemblyDoc swAssemblyDoc = (AssemblyDoc)swModelDoc;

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
                    DrawingDoc swDrawingDoc = (DrawingDoc)swModelDoc;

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

        private void RemoveHandlers()
        {
            switch (SolidWorksType)
            {
                case swDocumentTypes_e.swDocPART:
                    PartDoc swPartDoc = (PartDoc)swModelDoc;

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
                    AssemblyDoc swAssemblyDoc = (AssemblyDoc)swModelDoc;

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
                    DrawingDoc swDrawingDoc = (DrawingDoc)swModelDoc;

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

        private int ConfigurationChangedNotification()
        {
            Debug.Print(string.Format("Method: {0}", nameof(ConfigurationChangedNotification)));

            if (Properties.Settings.Default.SwitchConfigurationsAutomatically)
            {
                ActiveConfigurationName = swModelDoc.ConfigurationManager.ActiveConfiguration.Name;
            }

            return 1;
        }

        private int CustomPropertyAddedOrDeletedNotification(string propName, string Configuration, string Value, int valueType)
        {
            Debug.Print(string.Format("Method: {0} | propName: {1} | Configuration: {2} | Value: {3} | valueType {4}", nameof(CustomPropertyAddedOrDeletedNotification), propName, Configuration, Value, valueType));

            NotifyAllPropertiesChanged();

            return 1;
        }

        private int CustomPropertyChangedNotification(string propName, string Configuration, string oldValue, string NewValue, int valueType)
        {
            Debug.Print(string.Format("Method: {0} | propName: {1} | Configuration: {2} | oldValue: {3} | NewValue: {4} | valueType: {5}", nameof(CustomPropertyChangedNotification), propName, Configuration, oldValue, NewValue, valueType));

            NotifyAllPropertiesChanged();

            return 1;
        }

        private int DocumentDestroyedNotification(int DestroyType)
        {
            Debug.Print(string.Format("Method: {0} | DestroyType: {1}", nameof(DocumentDestroyedNotification), DestroyType));

            RemoveHandlers();
            SwModelDoc = null;
            swChildDoc = null;

            return 1;
        }

        private int DocumentRegenNotification(object stopFeature)
        {
            NotifyPropertyChanged(nameof(Weight));
            NotifyPropertyChanged(nameof(Material));
            NotifyPropertyChanged(nameof(Cost));
            NotifyPropertyChanged(nameof(IsReadOnly));
            return 1;
        }

        private int FileSavedNotification(int saveType, string FileName)
        {
            Debug.Print(string.Format("Method: {0} | saveType: {1} | FileName: {2}", nameof(FileSavedNotification), saveType, FileName));

            NotifyPropertyChanged(nameof(DocumentTitle));

            return 1;
        }

        private int ItemAddedNotification(int EntityType, string itemName)
        {
            Debug.Print(string.Format("Method: {0} | EntityType: {1} | itemName: {2}", nameof(ItemAddedNotification), EntityType, itemName));

            if (EntityType == (int)swNotifyEntityType_e.swNotifyConfiguration || EntityType == (int)swNotifyEntityType_e.swNotifyDerivedConfiguration)
            {
                AddConfigurationToList(itemName);

                if (Properties.Settings.Default.DeleteNumberOnNewConfiguration) swModelDoc.Extension.CustomPropertyManager[itemName].Delete2(PropertyNames.NUMBER);

                if (Properties.Settings.Default.SwitchConfigurationsAutomatically) ActiveConfigurationName = itemName;
            }
            else if (EntityType == (int)swNotifyEntityType_e.swNotifyDrawingView && swChildDoc == null)
            {
                GetDrawingReference();
                if (swChildDoc != null) SetDefaultValues();
            }

            return 1;
        }

        private int ItemDeletedNotification(int EntityType, string itemName)
        {
            Debug.Print(string.Format("Method: {0} | EntityType: {1} | itemName: {2}", nameof(ItemDeletedNotification), EntityType, itemName));

            if (EntityType == (int)swNotifyEntityType_e.swNotifyConfiguration || EntityType == (int)swNotifyEntityType_e.swNotifyDerivedConfiguration)
            {
                if (itemName == activeConfigurationName) ActiveConfigurationName = DOCUMENTPROPERTIES;

                configurationNames.Remove(itemName);
            }

            return 1;
        }

        private int ItemRenamedNotification(int EntityType, string oldName, string NewName)
        {
            Debug.Print(string.Format("Method: {0} | EntityType: {1} | oldName: {2} | NewName: {3}", nameof(ItemRenamedNotification), EntityType, oldName, NewName));

            if (EntityType == (int)swNotifyEntityType_e.swNotifyConfiguration || EntityType == (int)swNotifyEntityType_e.swNotifyDerivedConfiguration)
            {
                AddConfigurationToList(NewName);
                if (oldName == activeConfigurationName) ActiveConfigurationName = NewName;
                configurationNames.Remove(oldName);
            }

            return 1;
        }

        private int UnitsChangedNotification()
        {
            switch ((swDocumentTypes_e)DocumentType)
            {
                case swDocumentTypes_e.swDocPART:
                case swDocumentTypes_e.swDocASSEMBLY:
                    if (GetCustomPropertyValue(PropertyNames.WEIGHT).Contains(GetLinkedValueExpression(PropertyNames.LINKEDWEIGHT))) IsWeightLinked = true;
                    break;
                case swDocumentTypes_e.swDocDRAWING:
                    SetCustomPropertyValue(GetUnitOfMeasure(), PropertyNames.UNITOFMEASURE, string.Empty);
                    break;
            }

            return 1;
        }

        private int ActiveModelDocChangedNotification()
        {
            SwModelDoc = (ModelDoc2)SolidWorksPropertyManagerAddin.swApp.ActiveDoc;
            return 1;
        }

        #endregion

        #region Internal Methods

        private void AddConfigurationToList(string configurationName)
        {
            int i = 1;

            while (i < configurationNames.Count && string.Compare(configurationNames[i], configurationName) < 0)
            {
                i++;
            }

            configurationNames.Insert(i, configurationName);
        }

        private void GetDrawingReference()
        {
            if (swChildDoc != null) return;

            DrawingDoc swDrawingDoc = (DrawingDoc)swModelDoc;
            Sheet swSheet = swDrawingDoc.GetCurrentSheet();
            View swView = swDrawingDoc.GetFirstView();

            while (swView != null)
            {
                if (swView.Name == swSheet.CustomPropertyView && swView.ReferencedDocument != null)
                {
                    SetDrawingReference(swView);
                    return;
                }

                swView = swView.GetNextView();
            }

            swView = swDrawingDoc.GetFirstView();

            while (swView != null)
            {
                if (swView.ReferencedDocument != null)
                {
                    SetDrawingReference(swView);
                    return;
                }

                swView = swView.GetNextView();
            }
        }

        private string GetExtension()
        {
            switch (SolidWorksType)
            {
                case swDocumentTypes_e.swDocPART: return ".SLDPRT";
                case swDocumentTypes_e.swDocASSEMBLY: return ".SLDASM";
                case swDocumentTypes_e.swDocDRAWING: return ".SLDDRW";
                default: return "UNKNOWN FILE";
            }
        }

        private string GetMassSuffix()
        {
            if (swModelDoc == null) return string.Empty;

            switch ((swUnitsMassPropMass_e)swModelDoc.Extension.GetUserPreferenceInteger((int)swUserPreferenceIntegerValue_e.swUnitsMassPropMass, (int)swUserPreferenceOption_e.swDetailingNoOptionSpecified))
            {
                case swUnitsMassPropMass_e.swUnitsMassPropMass_Grams: return "g.";
                case swUnitsMassPropMass_e.swUnitsMassPropMass_Kilograms: return "kg.";
                case swUnitsMassPropMass_e.swUnitsMassPropMass_Milligrams: return "mg.";
                case swUnitsMassPropMass_e.swUnitsMassPropMass_Pounds: return "lbs.";
                default: return string.Empty;
            }
        }

        private string GetUnitOfMeasure()
        {
            if (swModelDoc == null) return string.Empty;

            switch ((swLengthUnit_e)swModelDoc.Extension.GetUserPreferenceInteger((int)swUserPreferenceIntegerValue_e.swUnitsLinear, (int)swUserPreferenceOption_e.swDetailingNoOptionSpecified))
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

        private void RenameConfiguration()
        {
            Configuration swConfig = swModelDoc.GetConfigurationByName(activeConfigurationName);
            if (swConfig == null) return;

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

        private void RenameConfigurationDescription()
        {
            Configuration swConfig = swModelDoc.GetConfigurationByName(activeConfigurationName);
            if (swConfig == null) return;

            swConfig.Description = Description;
            NotifyPropertyChanged(nameof(DescriptionIsRenamable));
        }

        private void SetDrawingReference(View swView)
        {
            swChildDoc = swView.ReferencedDocument;
            childConfigurationName = swView.ReferencedConfiguration;
            NotifyAllPropertiesChanged();
        }

        private void EnableDocChangeNotification()
        {
            SolidWorksPropertyManagerAddin.swApp.ActiveModelDocChangeNotify += ActiveModelDocChangedNotification;
            ActiveModelDocChangedNotification();
        }

        private void DisableDocChangeNotification()
        {
            SwModelDoc = null;
            SolidWorksPropertyManagerAddin.swApp.ActiveModelDocChangeNotify -= ActiveModelDocChangedNotification;
        }

        #endregion

        private void ShowOptions(object parameter)
        {
            OptionsView options = new OptionsView((string)parameter);
            options.ShowDialog();
        }

    }
}
