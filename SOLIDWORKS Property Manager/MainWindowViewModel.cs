using BaseObjects;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SOLIDWORKS_Property_Manager.Options;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Input;

namespace SOLIDWORKS_Property_Manager
{
    public class MainWindowViewModel : ViewModelBase, IChangeTracking
    {

        #region Constructors

        /// <summary>
        /// Create a new MainWindow ModelView, for Design Time purposes
        /// </summary>
        public MainWindowViewModel() { }

        /// <summary>
        /// Create a new Main Window ModelView
        /// </summary>
        /// <param name="swModelDoc">SolidWorks Document Object</param>
        public MainWindowViewModel(ModelDoc2 swModelDoc)
        {
            this.swModelDoc = swModelDoc;

            if (IsComponent)
            {
                List<string> newList = new List<string>((string[])swModelDoc.GetConfigurationNames());
                newList.Sort();
                newList.Insert(0, DOCUMENTPROPERTIES);

                ConfigurationNames = new ObservableCollection<string>(newList);
            }


            ActiveConfigurationName = DOCUMENTPROPERTIES;
        }

        #endregion Constructors

        #region Fields

        public const string DOCUMENTPROPERTIES = "Document Properties";
        private const string ISCHANGED = "IsChanged";

        Dictionary<string, object> propertyChanges = new Dictionary<string, object>();

        ModelDoc2 swModelDoc;
        CustomPropertyManager swCustomPropertyManager;

        ObservableCollection<string> configurationNames;
        string activeConfigurationName;

        string number;
        string childNumber;
        string description;
        string childDescription;
        string description2;
        string childDescription2;
        string materialLinkedValue;
        string materialEvaluationText;
        string material;
        string process;
        string finish;
        string weightLinkedValue;
        string weightEvaluationText;
        string weight;
        string vendor;
        string vendorNumber;
        string costLinkedValue;
        string costEvaluationText;
        string cost;
        string createdBy;
        string dateCreated;
        string checkedBy;
        string dateChecked;
        string approvedBy;
        string dateApproved;
        string status;
        string customer;
        string childCustomer;

        #endregion Fields

        #region Properties

        /// <summary>
        /// True if the SolidWorks Custom Properties contain changes
        /// </summary>
        public bool IsChanged
        {
            get { return propertyChanges.Count > 0; }
        }

        /// <summary>
        /// Title of the SolidWorks document
        /// </summary>
        public string Title
        {
            get { return swModelDoc != null ? swModelDoc.GetTitle() : "Design Instance"; }
            set
            {
                if (swModelDoc != null && Title != value)
                {
                    swModelDoc.SetTitle2(value);
                    NotifyPropertyChanged();
                }
            }
        }

        /// <summary>
        /// Filename of the SolidWorks document
        /// </summary>
        public string FileName
        {
            get { return swModelDoc != null ? swModelDoc.GetPathName() : "No File Open"; }
        }

        /// <summary>
        /// Type of SolidWorks document, 0 = None, 1 = Part, 2 = Assembly, 3 = Drawing
        /// </summary>
        public int DocumentType
        {
            get { return swModelDoc != null ? swModelDoc.GetType() : 3; }
        }

        /// <summary>
        /// Extension of the SolidWorks document
        /// </summary>
        public string DocumentExtension
        {
            get
            {
                switch (DocumentType)
                {
                    case 1: return ".SLDPRT";
                    case 2: return ".SLDASM";
                    case 3: return ".SLDDRW";
                    default: return "UNKNOWN FILE";
                }
            }
        }

        /// <summary>
        /// True if the SolidWorks document is a Part
        /// </summary>
        public bool IsPart
        {
            get { return DocumentType == 1; }
        }

        /// <summary>
        /// True if the SolidWorks document is an Assembly
        /// </summary>
        public bool IsAssembly
        {
            get { return DocumentType == 2; }
        }

        /// <summary>
        /// True if the SolidWorks document is a Drawing
        /// </summary>
        public bool IsDrawing
        {
            get { return DocumentType == 3; }
        }

        /// <summary>
        /// True if the SolidWorks document is a Component (Part or Assembly)
        /// </summary>
        public bool IsComponent
        {
            get { return DocumentType == 1 | DocumentType == 2; }
        }

        /// <summary>
        /// A collection of the configuration names in the Component
        /// </summary>
        public ObservableCollection<string> ConfigurationNames
        {
            get { return configurationNames; }
            set { SetValue(value, ref configurationNames); }
        }

        /// <summary>
        /// Name of the Active Configuration, setting this property will switch to the specified Configuration in SolidWorks
        /// </summary>
        public string ActiveConfigurationName
        {
            get { return activeConfigurationName == "" ? DOCUMENTPROPERTIES : activeConfigurationName; }
            set
            {
                if (value == DOCUMENTPROPERTIES) value = "";

                if (swModelDoc != null && value != activeConfigurationName)
                {
                    activeConfigurationName = value;
                    swCustomPropertyManager = swModelDoc.Extension.CustomPropertyManager[activeConfigurationName];

                    NotifyPropertyChanged();
                    NotifyPropertyChanged("IsDocumentProperties");
                    NotifyPropertyChanged("IsConfigurationSpecificProperties");

                    ShowConfigurationCommand.RaiseCanExecuteChanged();
                    RenameConfigurationCommand.RaiseCanExecuteChanged();

                    GetDocumentCustomProperties();
                }
            }
        }

        /// <summary>
        /// True if the active Configuration Represents the Document Properties of the SolidWorks Document
        /// </summary>
        public bool IsDocumentProperties
        {
            get { return ActiveConfigurationName == DOCUMENTPROPERTIES; }
        }

        /// <summary>
        /// SolidWorks Number value
        /// </summary>
        public string Number
        {
            get { return number; }
            set
            {
                if (SetCustomPropertyValue(value, ref number))
                {
                    GenerateNumberCommand.RaiseCanExecuteChanged();
                    RenameConfigurationCommand.RaiseCanExecuteChanged();
                    RenameDocumentCommand.RaiseCanExecuteChanged();
                    NotifyPropertyChanged("HasNumber");
                }
            }
        }

        /// <summary>
        /// True if there is a Number Present
        /// </summary>
        public bool HasNumber
        {
            get { return !string.IsNullOrEmpty(number); }
        }

        /// <summary>
        /// True if the reference document in the Drawing contains a Number value
        /// </summary>
        public bool ChildHasNumber
        {
            get { return !string.IsNullOrEmpty(childNumber); }
        }

        /// <summary>
        /// SolidWorks Description value
        /// </summary>
        public string Description
        {
            get { return description; }
            set { SetCustomPropertyValue(value, ref description); }
        }

        /// <summary>
        /// True if the refernce document in the Drawing contains a Description value
        /// </summary>
        public bool ChildHasDescription
        {
            get { return !string.IsNullOrEmpty(childDescription); }
        }

        /// <summary>
        /// SolidWorks Sub Description Value
        /// </summary>
        public string Description2
        {
            get { return description2; }
            set { SetCustomPropertyValue(value, ref description2); }
        }

        /// <summary>
        /// True if the reference document in the Drawing contains a Sub Description value
        /// </summary>
        public bool ChildHasSubDescription
        {
            get { return !string.IsNullOrEmpty(childDescription2); }
        }

        /// <summary>
        /// SolidWorks Material value
        /// </summary>
        public string Material
        {
            get { return material == materialEvaluationText ? materialLinkedValue : material; }
            set { if (SetCustomPropertyValue(value, ref material)) NotifyPropertyChanged("IsMaterialLinked"); }
        }

        /// <summary>
        /// True if the Material value is linked
        /// </summary>
        public bool IsMaterialLinked
        {
            get { return material == materialEvaluationText; }
            set
            {
                if (value != IsMaterialLinked)
                {
                    if (value)
                    {
                        Material = materialEvaluationText;
                    }
                    else
                    {
                        Material = materialLinkedValue;
                    }

                    NotifyPropertyChanged();
                }
            }
        }

        /// <summary>
        /// SolidWorks Process value
        /// </summary>
        public string Process
        {
            get { return process; }
            set { SetCustomPropertyValue(value, ref process); }
        }

        /// <summary>
        /// SolidWorks Finish value
        /// </summary>
        public string Finish
        {
            get { return finish; }
            set { SetCustomPropertyValue(value, ref finish); }
        }

        /// <summary>
        /// SolidWorks Weight value
        /// </summary>
        public string Weight
        {
            get { return weight == weightEvaluationText ? weightLinkedValue : weight; }
            set { if (SetCustomPropertyValue(value, ref weight)) NotifyPropertyChanged("IsWeightLinked"); }
        }

        /// <summary>
        /// True if the Weight value is linked
        /// </summary>
        public bool IsWeightLinked
        {
            get { return weight == weightEvaluationText; }
            set
            {
                if (value != IsWeightLinked)
                {
                    if (value)
                    {
                        Weight = weightEvaluationText;
                    }
                    else
                    {
                        Weight = weightLinkedValue;
                    }

                    NotifyPropertyChanged();
                }
            }
        }

        /// <summary>
        /// SolidWorks Vendor value
        /// </summary>
        public string Vendor
        {
            get { return vendor; }
            set { SetCustomPropertyValue(value, ref vendor); }
        }

        /// <summary>
        /// SolidWorks Vendor Number value
        /// </summary>
        public string VendorNumber
        {
            get { return vendorNumber; }
            set { SetCustomPropertyValue(value, ref vendorNumber); }
        }

        /// <summary>
        /// SolidWorks Cost value
        /// </summary>
        public string Cost
        {
            get { return cost == costEvaluationText ? costLinkedValue : cost; }
            set { if (SetCustomPropertyValue(value, ref cost)) NotifyPropertyChanged("IsCostLinked"); }
        }

        /// <summary>
        /// True of the Cost value is linked
        /// </summary>
        public bool IsCostLinked
        {
            get { return cost == costEvaluationText; }
            set
            {
                if (value != IsCostLinked)
                {
                    if (value)
                    {
                        Cost = costEvaluationText;
                    }
                    else
                    {
                        Cost = costLinkedValue;
                    }

                    NotifyPropertyChanged();
                }
            }
        }

        /// <summary>
        /// SolidWorks Created By value
        /// </summary>
        public string CreatedBy
        {
            get { return createdBy; }
            set { SetCustomPropertyValue(value, ref createdBy); }
        }

        /// <summary>
        /// SolidWorks Date Created value
        /// </summary>
        public string DateCreated
        {
            get { return dateCreated; }
            set { SetCustomPropertyValue(value, ref dateCreated); }
        }

        /// <summary>
        /// SolidWorks Checked By value
        /// </summary>
        public string CheckedBy
        {
            get { return checkedBy; }
            set { SetCustomPropertyValue(value, ref checkedBy); }
        }

        /// <summary>
        /// SolidWorks Date Checked value
        /// </summary>
        public string DateChecked
        {
            get { return dateChecked; }
            set { SetCustomPropertyValue(value, ref dateChecked); }
        }

        /// <summary>
        /// SolidWorks Approved By value
        /// </summary>
        public string ApprovedBy
        {
            get { return approvedBy; }
            set { SetCustomPropertyValue(value, ref approvedBy); }
        }

        /// <summary>
        /// SolidWorks Date Approved value
        /// </summary>
        public string DateApproved
        {
            get { return dateApproved; }
            set { SetCustomPropertyValue(value, ref dateApproved); }
        }

        /// <summary>
        /// SolidWorks Status value
        /// </summary>
        public string Status
        {
            get { return status; }
            set { SetCustomPropertyValue(value, ref status); }
        }

        /// <summary>
        /// SolidWorks Customer value
        /// </summary>
        public string Customer
        {
            get { return customer; }
            set { SetCustomPropertyValue(value, ref customer); }
        }

        /// <summary>
        /// True if the reference document in the Drawing contains a Customer value
        /// </summary>
        public bool ChildHasCustomer
        {
            get { return !string.IsNullOrEmpty(childCustomer); }
        }

        #endregion Properties

        #region Commands

        #region Show Configuration

        DelegateCommand showConfigurationCommand;

        /// <summary>
        /// Delegates ShowConfiguration.
        /// Shows the ActiveConfiguration in SolidWorks
        /// </summary>
        public DelegateCommand ShowConfigurationCommand
        {
            get { return showConfigurationCommand ?? (showConfigurationCommand = new DelegateCommand(ShowConfiguration, () => !string.IsNullOrEmpty(activeConfigurationName) && swModelDoc != null && activeConfigurationName != swModelDoc.ConfigurationManager.ActiveConfiguration.Name)); }
        }

        /// <summary>
        /// Shows the ActiveConfiguration in SolidWorks
        /// </summary>
        private void ShowConfiguration()
        {
            swModelDoc.ShowConfiguration2(activeConfigurationName);
            ShowConfigurationCommand.RaiseCanExecuteChanged();
        }

        #endregion Show Configuration

        #region Rename Configuration

        DelegateCommand renameConfigurationCommand;

        /// <summary>
        /// Delegates RenameConfiguration.
        /// Rename the ActiveConfiguration to the value of the Number Property
        /// </summary>
        public DelegateCommand RenameConfigurationCommand
        {
            get { return renameConfigurationCommand ?? (renameConfigurationCommand = new DelegateCommand(RenameConfiguration)); }
        }

        /// <summary>
        /// Rename the ActiveConfiguration to the value of the Number Property
        /// </summary>
        private void RenameConfiguration()
        {
            bool rename = (Keyboard.Modifiers == ModifierKeys.None);

            Configuration swConfiguration = swModelDoc.GetConfigurationByName(activeConfigurationName);

            if (rename)
            {
                swConfiguration.Name = number;
                swConfiguration.BOMPartNoSource = (int)swBOMPartNumberSource_e.swBOMPartNumber_ConfigurationName;
            }
            else
            {
                swConfiguration.BOMPartNoSource = (int)swBOMPartNumberSource_e.swBOMPartNumber_UserSpecified;
            }

            swConfiguration.AlternateName = number;
            swConfiguration.UseAlternateNameInBOM = true;

            if (rename)
            {
                int loc = configurationNames.IndexOf(activeConfigurationName);
                ConfigurationNames.Insert(loc, number);
                ActiveConfigurationName = number;

                ConfigurationNames.RemoveAt(loc + 1);
            }
        }

        #endregion Rename Configuration

        #region RenameDocument

        DelegateCommand renameDocumentCommand;

        /// <summary>
        /// Delegates RenameDocument.
        /// Tries to rename the SolidWorks file.
        /// </summary>
        public DelegateCommand RenameDocumentCommand
        {
            get { return renameDocumentCommand ?? (renameDocumentCommand = new DelegateCommand(RenameDocument, () => string.IsNullOrEmpty(FileName) && !string.IsNullOrEmpty(number))); }
        }

        /// <summary>
        /// Renames the Current Document to the Number value
        /// </summary>
        private void RenameDocument()
        {
            CopyPartNumber();
            Title = number;
        }

        #endregion

        #region CopyPartNumber

        DelegateCommand copyPartNumberCommand;

        /// <summary>
        /// Delegates CopyPartNumber
        /// Copies the current Number value to the System Clipboard.
        /// </summary>
        public DelegateCommand CopyPartNumberCommand
        {
            get { return copyPartNumberCommand ?? (copyPartNumberCommand = new DelegateCommand(CopyPartNumber)); }
        }

        /// <summary>
        /// Copies the current Number value to the System Clipboard.
        /// </summary>
        private void CopyPartNumber()
        {
            Clipboard.SetText(number);
        }

        #endregion CopyPartNumber

        #region GenerateNumber

        private DelegateCommand generateNumberCommand;

        /// <summary>
        /// Delegates GenerateNumber
        /// Generates a new Part Number
        /// </summary>
        public DelegateCommand GenerateNumberCommand
        {
            get { return generateNumberCommand ?? (generateNumberCommand = new DelegateCommand(GenerateNumber, () => string.IsNullOrEmpty(Number))); }
        }

        /// <summary>
        /// Generates a new Part Number
        /// </summary>
        private void GenerateNumber()
        {
            DateTime date = DateTime.UtcNow;

            int seconds = date.Hour * 60;
            seconds = (seconds + date.Minute) * 60;
            seconds += date.Second;

            Number = date.ToString("yy") + date.DayOfYear.ToString("D3") + "-" + seconds.ToString("D5");
            CopyPartNumber();
        }

        #endregion GenerateNumber

        #region GetChildNumber

        private DelegateCommand getChildNumberCommand;

        /// <summary>
        /// Delegates GetChildNumber
        /// Gets Drawing's Reference Component's Number value
        /// </summary>
        public DelegateCommand GetChildNumberCommand
        {
            get { return getChildNumberCommand ?? (getChildNumberCommand = new DelegateCommand(GetChildNumber, () => ChildHasNumber)); }
        }

        /// <summary>
        /// Gets Drawing's Reference Component's Number value
        /// </summary>
        private void GetChildNumber()
        {
            Number = childNumber;
        }

        #endregion GetChildNumber

        #region GetChildDescription

        private DelegateCommand getChildDescriptionCommand;

        /// <summary>
        /// Delegates GetChildDescription
        /// Gets the Drawing's Reference Component Description value
        /// </summary>
        public DelegateCommand GetChildDescriptionCommand
        {
            get { return getChildDescriptionCommand ?? (getChildDescriptionCommand = new DelegateCommand(GetChildDescription, () => ChildHasDescription)); }
        }

        /// <summary>
        /// Gets the Drawing's Reference Component Description value
        /// </summary>
        private void GetChildDescription()
        {
            Description = childDescription;
        }

        #endregion GetChildDescription

        #region GetChildSubDescription

        private DelegateCommand getChildSubDescriptionCommand;

        /// <summary>
        /// Delegates GetChildSubDescription
        /// Gets the Drawing's Reference Component Sub Description value
        /// </summary>
        public DelegateCommand GetChildSubDescriptionCommand
        {
            get { return getChildSubDescriptionCommand ?? (getChildSubDescriptionCommand = new DelegateCommand(GetChildSubDescription, () => ChildHasSubDescription)); }
        }

        /// <summary>
        /// Gets the Drawing's Reference Component Sub Description value
        /// </summary>
        private void GetChildSubDescription()
        {
            Description2 = childDescription2;
        }

        #endregion GetChildSubDescription

        #region GetCustomer

        DelegateCommand getCustomerCommand;

        /// <summary>
        /// Delegates GetCustomer
        /// Gets the Drawing's Reference Component Customer value
        /// </summary>
        public DelegateCommand GetCustomerCommand
        {
            get { return getCustomerCommand ?? (getCustomerCommand = new DelegateCommand(GetChildCustomer, () => ChildHasCustomer)); }
        }

        /// <summary>
        /// Gets the Drawing's Reference Component Customer value
        /// </summary>
        private void GetChildCustomer()
        {
            Customer = childCustomer;
        }

        #endregion GetCustomer

        #region Apply

        DelegateCommand acceptCommand;
        public DelegateCommand AcceptCommand
        {
            get { return acceptCommand ?? (acceptCommand = new DelegateCommand(AcceptChanges)); }
        }

        /// <summary>
        /// Accept the new SolidWorks Custom Property values and apply them to the document
        /// </summary>
        public void AcceptChanges()
        {
            bool close = (Keyboard.Modifiers != ModifierKeys.None);

            SetSolidWorksPropertyValue(PropertyNames.NUMBER, number);
            SetSolidWorksPropertyValue(PropertyNames.DESCRIPTION, description);
            SetSolidWorksPropertyValue(PropertyNames.DESCRIPTION2, description2);
            SetSolidWorksPropertyValue(PropertyNames.CREATEDBY, createdBy);
            SetSolidWorksPropertyValue(PropertyNames.DATECREATED, dateCreated);
            SetSolidWorksPropertyValue(PropertyNames.STATUS, status);
            SetSolidWorksPropertyValue(PropertyNames.CUSTOMER, customer);

            if (DocumentType == 3)
            {
                SetSolidWorksPropertyValue(PropertyNames.CHECKEDBY, checkedBy);
                SetSolidWorksPropertyValue(PropertyNames.DATECHECKED, dateChecked);
                SetSolidWorksPropertyValue(PropertyNames.APPROVEDBY, approvedBy);
                SetSolidWorksPropertyValue(PropertyNames.DATEAPPROVED, dateApproved);
            }
            else
            {
                SetSolidWorksPropertyValue(PropertyNames.MATERIAL, material);
                SetSolidWorksPropertyValue(PropertyNames.PROCESS, process);
                SetSolidWorksPropertyValue(PropertyNames.FINISH, finish);
                SetSolidWorksPropertyValue(PropertyNames.WEIGHT, weight);
                SetSolidWorksPropertyValue(PropertyNames.VENDOR, vendor);
                SetSolidWorksPropertyValue(PropertyNames.VENDORNUMBER, vendorNumber);
                SetSolidWorksPropertyValue(PropertyNames.COST, cost);
            }

            if (close) RequestViewClose();

            propertyChanges.Clear();
            NotifyPropertyChanged(ISCHANGED);
            ResetCommand.RaiseCanExecuteChanged();
            AcceptCommand.RaiseCanExecuteChanged();
        }

        #endregion Apply

        #region Close

        DelegateCommand closeCommand;
        public DelegateCommand CloseCommand
        {
            get { return closeCommand ?? (closeCommand = new DelegateCommand(RequestViewClose)); }
        }

        #endregion Close

        #region Reset

        DelegateCommand resetCommand;

        public DelegateCommand ResetCommand
        {
            get { return resetCommand ?? (resetCommand = new DelegateCommand(ResetChanges, () => IsChanged)); }
        }

        /// <summary>
        /// Cancel and restore the SolidWorks Custom Property values to their previous values
        /// </summary>
        public void ResetChanges()
        {
            bool close = (Keyboard.Modifiers != ModifierKeys.None);

            do
            {
                var p = propertyChanges.ElementAt(0);
                GetType().GetRuntimeProperty(p.Key).SetValue(this, p.Value);
            } while (propertyChanges.Count > 0);

            if (close) RequestViewClose();
        }

        #endregion Reset

        #region ShowOptions

        DelegateCommandParam showOptionsCommand;
        public DelegateCommandParam ShowOptionsCommand
        {
            get { return showOptionsCommand ?? (showOptionsCommand = new DelegateCommandParam(ShowOptions)); }
        }

        private void ShowOptions(object tabToShow)
        {
            OptionsView view = new OptionsView((string)tabToShow);
            view.ShowDialog();
        }

        #endregion

        #endregion Commands

        #region SolidWorks Property Manipulation

        /// <summary>
        /// Change the value of the SolidWorks Custom Property, does not apply the changes to the document
        /// </summary>
        /// <typeparam name="T">Type of Value</typeparam>
        /// <param name="value">New value for the SolidWorks Custom Property</param>
        /// <param name="field">Backing Field used for the calling Property</param>
        /// <param name="propertyName">Name of the Property to change. Leave blank to automatically use the calling Property's name</param>
        /// <returns></returns>
        private bool SetCustomPropertyValue<T>(T value, ref T field, [CallerMemberName] string propertyName = null)
        {
            if ((value == null && field != null) || !value.Equals(field))
            {
                bool changed = IsChanged;

                if (!propertyChanges.ContainsKey(propertyName))
                {
                    propertyChanges.Add(propertyName, field);
                }
                else if ((propertyChanges[propertyName] == null && value != null) || (value == null && propertyChanges[propertyName] != null) || (propertyChanges[propertyName] != null && propertyChanges[propertyName].Equals(value)))
                {
                    propertyChanges.Remove(propertyName);
                }

                field = value;
                NotifyPropertyChanged(propertyName);

                if (changed != IsChanged)
                {
                    NotifyPropertyChanged("IsChanged");
                    AcceptCommand.RaiseCanExecuteChanged();
                    ResetCommand.RaiseCanExecuteChanged();
                }

                return true;
            }

            return false;
        }

        /// <summary>
        /// Gets the SolidWorks Custom Properties from the ModelDoc2 Object
        /// </summary>
        private void GetDocumentCustomProperties()
        {
            if (DocumentType == 3)
            {
                CheckedBy = GetSolidWorksPropertyValue(PropertyNames.CHECKEDBY);
                DateChecked = GetSolidWorksPropertyValue(PropertyNames.DATECHECKED);
                ApprovedBy = GetSolidWorksPropertyValue(PropertyNames.APPROVEDBY);
                DateApproved = GetSolidWorksPropertyValue(PropertyNames.DATEAPPROVED);

                DrawingDoc swDrawingDoc = (DrawingDoc)swModelDoc;

                Sheet swSheet = swDrawingDoc.GetCurrentSheet();
                View swView = swDrawingDoc.GetFirstView();

                while (swView != null)
                {
                    if (swView.Name == swSheet.CustomPropertyView) break;
                    swView = swView.GetNextView();
                }

                if (swView == null)
                {
                    swView = swDrawingDoc.GetFirstView();

                    while (swView != null)
                    {
                        if (swView.ReferencedDocument != null) break;
                        swView = swView.GetNextView();
                    }
                }

                if (swView != null && swView.ReferencedDocument != null)
                {
                    ModelDoc2 childModelDoc = swView.ReferencedDocument;
                    string childReferenceConfigurationName = swView.ReferencedConfiguration;

                    childNumber = GetDrawingReferenceComponentPropertyValue(PropertyNames.NUMBER, childModelDoc, childReferenceConfigurationName);
                    childDescription = GetDrawingReferenceComponentPropertyValue(PropertyNames.DESCRIPTION, childModelDoc, childReferenceConfigurationName);
                    childDescription2 = GetDrawingReferenceComponentPropertyValue(PropertyNames.DESCRIPTION2, childModelDoc, childReferenceConfigurationName);
                    childCustomer = GetDrawingReferenceComponentPropertyValue(PropertyNames.CUSTOMER, childModelDoc, childReferenceConfigurationName);
                }
            }
            else
            {
                materialEvaluationText = GetLinkedValueTextExpression(PropertyNames.LINKEDMATERIAL);
                materialLinkedValue = GetLinkedPropertyValue(materialEvaluationText);
                Material = GetSolidWorksPropertyValue(PropertyNames.MATERIAL);
                if (string.IsNullOrEmpty(material) && Properties.Settings.Default.LinkMaterialDefault) Material = materialEvaluationText;

                Process = GetSolidWorksPropertyValue(PropertyNames.PROCESS);
                if (string.IsNullOrEmpty(process) && !string.IsNullOrEmpty(Properties.Settings.Default.DefaultProcess)) Process = Properties.Settings.Default.DefaultProcess;

                Finish = GetSolidWorksPropertyValue(PropertyNames.FINISH);
                if (string.IsNullOrEmpty(finish) && !string.IsNullOrEmpty(Properties.Settings.Default.DefaultFinish)) Finish = Properties.Settings.Default.DefaultFinish;

                weightEvaluationText = GetLinkedValueTextExpression(PropertyNames.LINKEDWEIGHT) + " " + GetMassSuffix();
                weightLinkedValue = GetLinkedPropertyValue(weightEvaluationText);
                Weight = GetSolidWorksPropertyValue(PropertyNames.WEIGHT);
                if (string.IsNullOrEmpty(weight) && Properties.Settings.Default.LinkWeightDefault) Weight = weightEvaluationText;

                Vendor = GetSolidWorksPropertyValue(PropertyNames.VENDOR);
                if (string.IsNullOrEmpty(vendor) && !string.IsNullOrEmpty(Properties.Settings.Default.DefaultVendor)) Vendor = Properties.Settings.Default.DefaultVendor;

                VendorNumber = GetSolidWorksPropertyValue(PropertyNames.VENDORNUMBER);

                costEvaluationText = GetLinkedValueTextExpression(PropertyNames.LINKEDCOST);
                costLinkedValue = GetLinkedPropertyValue(costEvaluationText);
                Cost = GetSolidWorksPropertyValue(PropertyNames.COST);
                if (string.IsNullOrEmpty(cost) && Properties.Settings.Default.LinkCostDefault) Cost = costEvaluationText;
            }

            Number = GetSolidWorksPropertyValue(PropertyNames.NUMBER);
            if (string.IsNullOrEmpty(number) && DocumentType == 3 && Properties.Settings.Default.GetNumberDefault) Number = childNumber;
            if (string.IsNullOrEmpty(number) && Properties.Settings.Default.GenerateNewNumber) GenerateNumber();

            Description = GetSolidWorksPropertyValue(PropertyNames.DESCRIPTION);
            if (string.IsNullOrEmpty(description) && Properties.Settings.Default.GetDescriptionDefault) Description = childDescription;

            //Copies old information from previous version
            string subDescription = GetSolidWorksPropertyValue(PropertyNames.SUBDESCRIPTION);

            Description2 = GetSolidWorksPropertyValue(PropertyNames.DESCRIPTION2);
            if (string.IsNullOrEmpty(description2) && !string.IsNullOrEmpty(subDescription)) Description2 = subDescription;
            if (string.IsNullOrEmpty(description2) && Properties.Settings.Default.GetSubDescriptionDefault) Description2 = childDescription2;

            CreatedBy = GetSolidWorksPropertyValue(PropertyNames.CREATEDBY);
            if (string.IsNullOrEmpty(createdBy) && !string.IsNullOrEmpty(Properties.Settings.Default.DefaultUser)) CreatedBy = Properties.Settings.Default.DefaultUser;

            DateCreated = GetSolidWorksPropertyValue(PropertyNames.DATECREATED);
            if (string.IsNullOrEmpty(DateCreated) && Properties.Settings.Default.SetDateCreatedDefault) DateCreated = DateTime.Today.Date.ToString("d");

            Status = GetSolidWorksPropertyValue(PropertyNames.STATUS);
            if (string.IsNullOrEmpty(status) && !string.IsNullOrEmpty(Properties.Settings.Default.DefaultStatus)) Status = Properties.Settings.Default.DefaultStatus;

            Customer = GetSolidWorksPropertyValue(PropertyNames.CUSTOMER);
            if (string.IsNullOrEmpty(customer) && Properties.Settings.Default.GetCustomerDefault) Customer = childCustomer;
            if (string.IsNullOrEmpty(customer) && !string.IsNullOrEmpty(Properties.Settings.Default.DefaultCustomer)) Customer = Properties.Settings.Default.DefaultCustomer;
            
            propertyChanges.Clear();
            NotifyPropertyChanged(ISCHANGED);
        }

        /// <summary>
        /// Get a SolidWorks Custom Property Value
        /// </summary>
        /// <param name="propertyName">Name of the SolidWorks Custom Property value to get</param>
        /// <param name="getResolvedValue">If the value should be the resolved value, false by defaut</param>
        /// <returns>String with the SolidWorks Custom Property value</returns>
        private string GetSolidWorksPropertyValue(string propertyName, bool getResolvedValue = false)
        {
            string value;
            string resolvedValue;
            bool wasResolved;

            swCustomPropertyManager.Get5(propertyName, true, out value, out resolvedValue, out wasResolved);

            if (getResolvedValue)
            {
                return resolvedValue;
            }
            else
            {
                return value;
            }
        }

        /// <summary>
        /// Get the linked value of a SolidWorks Custom Property
        /// </summary>
        /// <param name="propertyName">Name of the SolidWorks Custom Property to get</param>
        /// <param name="linkTextExpression">Expression text used in SolidWorks to resolve a linked value</param>
        /// <returns>The resolved, calculated value of the expression text for the specific property value</returns>
        private string GetLinkedPropertyValue(string linkTextExpression)
        {
            string linkEvalation = "Link Evalation Property";

            swCustomPropertyManager.Add3(linkEvalation, (int)swCustomInfoType_e.swCustomInfoText, linkTextExpression, (int)swCustomPropertyAddOption_e.swCustomPropertyDeleteAndAdd);

            string newValue = GetSolidWorksPropertyValue(linkEvalation, true);

            swCustomPropertyManager.Delete2(linkEvalation);

            return newValue;
        }

        /// <summary>
        /// Generates the LinkTextExpression needed to solve for linked values in SolidWorks
        /// </summary>
        /// <param name="linkTextPrefix">The prefix specified how the string should beging.
        /// These values can be found in Constants.StringsAndEnums. Valid from that object begin with "SW"</param>
        /// <returns>The Link Expression required for GetLinkedPropertyValue</returns>
        private string GetLinkedValueTextExpression(string linkTextPrefix)
        {
            if (!string.IsNullOrEmpty(activeConfigurationName)) linkTextPrefix += "@" + activeConfigurationName;

            linkTextPrefix += "@" + Title + DocumentExtension;

            return "\"" + linkTextPrefix + "\"";
        }

        /// <summary>
        /// Get a SolidWorks Custom Property value from a ModelDoc2 Object
        /// </summary>
        /// <param name="propertyName">Name of the Custom Proeprty Value to get</param>
        /// <param name="drawingComponentModelDoc">ModelDoc2 object of the document to get the Custom Property value from</param>
        /// <param name="configurationName">Name of the configuration to try to get the Custom Property value from. 
        /// If no value exists in the specied Configuration Name, and exists at the Document level, that value will be returned instead.
        /// Specifying an empty string will return the value from the Document Properties instead of a Configuration Specific value.</param>
        /// <returns>Returns the resolved value of the Custom Property in the specified ModelDoc2 object. If no property by that name exists, returns an empty string.</returns>
        private string GetDrawingReferenceComponentPropertyValue(string customPropertyName, ModelDoc2 drawingComponentModelDoc, string configurationName)
        {
            if (drawingComponentModelDoc == null) return string.Empty;

            string value;
            string resolvedValue;
            bool wasResolved;

            swCustomInfoGetResult_e result = (swCustomInfoGetResult_e)drawingComponentModelDoc.Extension.CustomPropertyManager[configurationName].Get5(customPropertyName, true, out value, out resolvedValue, out wasResolved);

            if (result == swCustomInfoGetResult_e.swCustomInfoGetResult_NotPresent)
            {
                result = (swCustomInfoGetResult_e)drawingComponentModelDoc.Extension.CustomPropertyManager[""].Get5(customPropertyName, true, out value, out resolvedValue, out wasResolved);

                if (result == swCustomInfoGetResult_e.swCustomInfoGetResult_NotPresent)
                {
                    return "";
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
        /// Gets the suffix value of the Mass Properties used in the ModelDoc2 Object
        /// </summary>
        /// <returns>String with the suffix for mass with no spaces</returns>
        private string GetMassSuffix()
        {
            switch ((swUnitsMassPropMass_e)swModelDoc.Extension.GetUserPreferenceInteger((int)swUserPreferenceIntegerValue_e.swUnitsMassPropMass, (int)swUserPreferenceOption_e.swDetailingNoOptionSpecified))
            {
                case swUnitsMassPropMass_e.swUnitsMassPropMass_Grams: return "g.";
                case swUnitsMassPropMass_e.swUnitsMassPropMass_Kilograms: return "kg.";
                case swUnitsMassPropMass_e.swUnitsMassPropMass_Milligrams: return "mg.";
                case swUnitsMassPropMass_e.swUnitsMassPropMass_Pounds: return "lbs.";
                default: return string.Empty;
            }
        }

        /// <summary>
        /// Add or Edit a SolidWorks Custom Property Value.
        /// This value will be applied to the current swCustomPropertyManager.
        /// </summary>
        /// <param name="customPropertyName"></param>
        /// <param name="value"></param>
        private void SetSolidWorksPropertyValue(string customPropertyName, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                swCustomPropertyManager.Add3(customPropertyName, (int)swCustomInfoType_e.swCustomInfoText, value, (int)swCustomPropertyAddOption_e.swCustomPropertyDeleteAndAdd);
            }
            else
            {
                swCustomPropertyManager.Delete2(customPropertyName);
            }
        }

        #endregion SolidWorks Property Manipulation

    }
}
