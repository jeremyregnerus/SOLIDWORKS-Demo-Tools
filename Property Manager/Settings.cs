// <copyright file="Settings.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Runtime.Serialization;
using System.Windows;
using System.Windows.Documents;
using JSR.BaseClassLibrary;
using JSR.Serialization;
using SolidWorks.Interop.swconst;

namespace PropertyManager
{
    /// <summary>
    /// Defines the options the property manager uses.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.OrderingRules", "SA1201:Elements should appear in the correct order", Justification = "Fields stored with Properties for simplicity.")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2227:Collection properties should be read only", Justification = "Replacing Lists for this project.")]
    [DataContract]
    public class Settings : BaseClass, ISettings
    {
        /// <summary>
        /// Gets the filepath for the settings file.
        /// </summary>
        public static string SettingsFilePath { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SOLIDWORKS Demo Tools", "property manager settings.xml");

        [DataMember]
        private bool propertyEditingEnabled = true;

        /// <inheritdoc/>
        public bool PropertyEditingEnabled
        {
            get => propertyEditingEnabled;

            set => SetValue(value, ref propertyEditingEnabled);
        }

        [DataMember]
        private string defaultUser;

        /// <inheritdoc/>
        public string DefaultUser
        {
            get => defaultUser;

            set => SetValue(value, ref defaultUser);
        }

        [DataMember]
        private List<string> userList = new List<string>();

        /// <inheritdoc/>
        public List<string> UserList
        {
            get => userList;

            set => SetValue(value, ref userList);
        }

        [DataMember]
        private string defaultMaterial;

        /// <inheritdoc/>
        public string DefaultMaterial
        {
            get => defaultMaterial;

            set => SetValue(value, ref defaultMaterial);
        }

        [DataMember]
        private List<string> materialList = new List<string>();

        /// <inheritdoc/>
        public List<string> MaterialList
        {
            get => materialList;

            set => SetValue(value, ref materialList);
        }

        [DataMember]
        private string defaultProcess;

        /// <inheritdoc/>
        public string DefaultProcess
        {
            get => defaultProcess;

            set => SetValue(value, ref defaultProcess);
        }

        [DataMember]
        private List<string> processList = new List<string>();

        /// <inheritdoc/>
        public List<string> ProcessList
        {
            get => processList;

            set => SetValue(value, ref processList);
        }

        [DataMember]
        private string defaultFinish;

        /// <inheritdoc/>
        public string DefaultFinish
        {
            get => defaultFinish;

            set => SetValue(value, ref defaultFinish);
        }

        [DataMember]
        private List<string> finishList = new List<string>();

        /// <inheritdoc/>
        public List<string> FinishList
        {
            get => finishList;

            set => SetValue(value, ref finishList);
        }

        [DataMember]
        private string defaultVendor;

        /// <inheritdoc/>
        public string DefaultVendor
        {
            get => defaultVendor;

            set => SetValue(value, ref defaultVendor);
        }

        [DataMember]
        private List<string> vendorList = new List<string>();

        /// <inheritdoc/>
        public List<string> VendorList
        {
            get => vendorList;

            set => SetValue(value, ref vendorList);
        }

        [DataMember]
        private string defaultStatus;

        /// <inheritdoc/>
        public string DefaultStatus
        {
            get => defaultStatus;

            set => SetValue(value, ref defaultStatus);
        }

        [DataMember]
        private List<string> statusList = new List<string>();

        /// <inheritdoc/>
        public List<string> StatusList
        {
            get => statusList;

            set => SetValue(value, ref statusList);
        }

        [DataMember]
        private string defaultCustomer;

        /// <inheritdoc/>
        public string DefaultCustomer
        {
            get => defaultCustomer;

            set => SetValue(value, ref defaultCustomer);
        }

        [DataMember]
        private List<string> customerList = new List<string>();

        /// <inheritdoc/>
        public List<string> CustomerList
        {
            get => customerList;

            set => SetValue(value, ref customerList);
        }

        [DataMember]
        private bool editLists = true;

        /// <inheritdoc/>
        public bool EditLists
        {
            get => editLists;

            set => SetValue(value, ref editLists);
        }

        [DataMember]
        private bool linkMaterial = true;

        /// <inheritdoc/>
        public bool LinkMaterial
        {
            get => linkMaterial;

            set => SetValue(value, ref linkMaterial);
        }

        [DataMember]
        private bool linkWeight = true;

        /// <inheritdoc/>
        public bool LinkWeight
        {
            get => linkWeight;

            set => SetValue(value, ref linkWeight);
        }

        [DataMember]
        private bool linkCost = true;

        /// <inheritdoc/>
        public bool LinkCost
        {
            get => linkCost;

            set => SetValue(value, ref linkCost);
        }

        [DataMember]
        private bool getNumberFromReference = true;

        /// <inheritdoc/>
        public bool GetNumberFromReference
        {
            get => getNumberFromReference;

            set => SetValue(value, ref getNumberFromReference);
        }

        [DataMember]
        private bool getDescriptionFromReference = true;

        /// <inheritdoc/>
        public bool GetDescriptionFromReference
        {
            get => getDescriptionFromReference;

            set => SetValue(value, ref getDescriptionFromReference);
        }

        [DataMember]
        private bool getStatusFromReference = true;

        /// <inheritdoc/>
        public bool GetStatusFromReference
        {
            get => getStatusFromReference;

            set => SetValue(value, ref getStatusFromReference);
        }

        [DataMember]
        private bool getCustomerFromReference = true;

        /// <inheritdoc/>
        public bool GetCustomerFromReference
        {
            get => getCustomerFromReference;

            set => SetValue(value, ref getCustomerFromReference);
        }

        [DataMember]
        private bool getProjectFromReference = true;

        /// <inheritdoc/>
        public bool GetProjectFromReference
        {
            get => getProjectFromReference;

            set => SetValue(value, ref getProjectFromReference);
        }

        [DataMember]
        private bool getRevisionFromReference = true;

        /// <inheritdoc/>
        public bool GetRevisionFromReference
        {
            get => getRevisionFromReference;

            set => SetValue(value, ref getRevisionFromReference);
        }

        [DataMember]
        private bool useConfigurationSpecificProperties = false;

        /// <inheritdoc/>
        public bool UseConfigurationSpecificProperties
        {
            get => useConfigurationSpecificProperties;

            set => SetValue(value, ref useConfigurationSpecificProperties);
        }

        [DataMember]
        private bool switchConfigurationsAutomatically = false;

        /// <inheritdoc/>
        public bool SwitchConfigurationsAutomatically
        {
            get => switchConfigurationsAutomatically;

            set => SetValue(value, ref switchConfigurationsAutomatically);
        }

        [DataMember]
        private bool deleteNumberOnNewConfiguration = true;

        /// <inheritdoc/>
        public bool DeleteNumberOnNewConfiguration
        {
            get => deleteNumberOnNewConfiguration;

            set => SetValue(value, ref deleteNumberOnNewConfiguration);
        }

        [DataMember]
        private bool generateNumber = true;

        /// <inheritdoc/>
        public bool GenerateNumber
        {
            get => generateNumber;

            set => SetValue(value, ref generateNumber);
        }

        [DataMember]
        private bool setDateCreated = true;

        /// <inheritdoc/>
        public bool SetDateCreated
        {
            get => setDateCreated;

            set => SetValue(value, ref setDateCreated);
        }

        [DataMember]
        private bool changeDocumentName = true;

        /// <inheritdoc/>
        public bool ChangeDocumentName
        {
            get => changeDocumentName;

            set => SetValue(value, ref changeDocumentName);
        }

        [DataMember]
        private bool renameDocumentToNumber = true;

        /// <inheritdoc/>
        public bool RenameDocumentToNumber
        {
            get => renameDocumentToNumber;

            set => SetValue(value, ref renameDocumentToNumber);
        }

        [DataMember]
        private bool renameDocumentToDescription = false;

        /// <inheritdoc/>
        public bool RenameDocumentToDescription
        {
            get => renameDocumentToDescription;

            set => SetValue(value, ref renameDocumentToDescription);
        }

        [DataMember]
        private bool renameDocumentToNumberDescription = false;

        /// <inheritdoc/>
        public bool RenameDocumentToNumberDescription
        {
            get => renameDocumentToNumberDescription;

            set => SetValue(value, ref renameDocumentToNumberDescription);
        }

        [DataMember]
        private bool enablePDMProperties = true;

        /// <inheritdoc/>
        public bool EnablePDMProperites
        {
            get => enablePDMProperties;

            set => SetValue(value, ref enablePDMProperties);
        }

        /// <summary>
        /// Loads the settings from the roaming appdata folder.
        /// </summary>
        /// <returns>The settings for this session.</returns>
        public static Settings Load()
        {
            Settings settings = new Settings();

            try
            {
                if (File.Exists(SettingsFilePath))
                {
                    DataContractFileSerializer<Settings> serializer = new DataContractFileSerializer<Settings>();
                    return serializer.LoadFile(SettingsFilePath);
                }
                else
                {
                    return settings;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return settings;
            }
        }

        /// <summary>
        /// Saves the provided settings to the roaming appdata folder.
        /// </summary>
        /// <param name="settings">Settings to save.</param>
        public static void Save(Settings settings)
        {
            try
            {
                if (settings != null)
                {
                    if (!Directory.Exists(Path.GetDirectoryName(SettingsFilePath)))
                    {
                        Directory.CreateDirectory(Path.GetDirectoryName(SettingsFilePath));
                    }

                    DataContractFileSerializer<Settings> serializer = new DataContractFileSerializer<Settings>();
                    serializer.SaveFile(settings, SettingsFilePath);
                    settings.AcceptChanges();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
