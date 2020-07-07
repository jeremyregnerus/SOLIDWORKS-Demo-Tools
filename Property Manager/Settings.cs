// <copyright file="Settings.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Windows;
using JSR.BaseClassLibrary;
using JSR.Serialization;

namespace PropertyManager
{
    /// <summary>
    /// Defines the options the property manager uses.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Usage", "CA2227:Collection properties should be read only", Justification = "Replacing Lists for this project.")]
    [DataContract]
    public class Settings : BaseClass, ISettings
    {
        [DataMember]
        private bool propertyEditingEnabled = true;

        [DataMember]
        private string defaultUser;

        [DataMember]
        private List<string> userList = new List<string>();

        [DataMember]
        private string defaultMaterial;

        [DataMember]
        private List<string> materialList = new List<string>();

        [DataMember]
        private string defaultProcess;

        [DataMember]
        private List<string> processList = new List<string>();

        [DataMember]
        private string defaultFinish;

        [DataMember]
        private List<string> finishList = new List<string>();

        [DataMember]
        private string defaultVendor;

        [DataMember]
        private List<string> vendorList = new List<string>();

        [DataMember]
        private string defaultStatus;

        [DataMember]
        private List<string> statusList = new List<string>();

        [DataMember]
        private string defaultCustomer;

        [DataMember]
        private List<string> customerList = new List<string>();

        [DataMember]
        private bool editLists = true;

        [DataMember]
        private bool linkMaterial = true;

        [DataMember]
        private bool linkWeight = true;

        [DataMember]
        private bool linkCost = true;

        [DataMember]
        private bool getNumberFromReference = true;

        [DataMember]
        private bool getDescriptionFromReference = true;

        [DataMember]
        private bool getStatusFromReference = true;

        [DataMember]
        private bool getCustomerFromReference = true;

        [DataMember]
        private bool getProjectFromReference = true;

        [DataMember]
        private bool getRevisionFromReference = true;

        [DataMember]
        private bool useConfigurationSpecificProperties = false;

        [DataMember]
        private bool switchConfigurationsAutomatically = false;

        [DataMember]
        private bool deleteNumberOnNewConfiguration = true;

        [DataMember]
        private bool generateNumber = true;

        [DataMember]
        private bool setDateCreated = true;

        [DataMember]
        private bool changeDocumentName = true;

        [DataMember]
        private bool renameDocumentToNumber = true;

        [DataMember]
        private bool renameDocumentToDescription = false;

        [DataMember]
        private bool renameDocumentToNumberDescription = false;

        [DataMember]
        private bool enablePDMProperties = true;

        /// <summary>
        /// Gets the filepath for the settings file.
        /// </summary>
        public static string SettingsFilePath { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SOLIDWORKS Demo Tools", "property manager settings.xml");

        /// <inheritdoc/>
        public bool PropertyEditingEnabled
        {
            get => propertyEditingEnabled;

            set => SetValue(value, ref propertyEditingEnabled);
        }

        /// <inheritdoc/>
        public string DefaultUser
        {
            get => defaultUser;

            set => SetValue(value, ref defaultUser);
        }

        /// <inheritdoc/>
        public List<string> UserList
        {
            get => userList;

            set => SetValue(value, ref userList);
        }

        /// <inheritdoc/>
        public string DefaultMaterial
        {
            get => defaultMaterial;

            set => SetValue(value, ref defaultMaterial);
        }

        /// <inheritdoc/>
        public List<string> MaterialList
        {
            get => materialList;

            set => SetValue(value, ref materialList);
        }

        /// <inheritdoc/>
        public string DefaultProcess
        {
            get => defaultProcess;

            set => SetValue(value, ref defaultProcess);
        }

        /// <inheritdoc/>
        public List<string> ProcessList
        {
            get => processList;

            set => SetValue(value, ref processList);
        }

        /// <inheritdoc/>
        public string DefaultFinish
        {
            get => defaultFinish;

            set => SetValue(value, ref defaultFinish);
        }

        /// <inheritdoc/>
        public List<string> FinishList
        {
            get => finishList;

            set => SetValue(value, ref finishList);
        }

        /// <inheritdoc/>
        public string DefaultVendor
        {
            get => defaultVendor;

            set => SetValue(value, ref defaultVendor);
        }

        /// <inheritdoc/>
        public List<string> VendorList
        {
            get => vendorList;

            set => SetValue(value, ref vendorList);
        }

        /// <inheritdoc/>
        public string DefaultStatus
        {
            get => defaultStatus;

            set => SetValue(value, ref defaultStatus);
        }

        /// <inheritdoc/>
        public List<string> StatusList
        {
            get => statusList;

            set => SetValue(value, ref statusList);
        }

        /// <inheritdoc/>
        public string DefaultCustomer
        {
            get => defaultCustomer;

            set => SetValue(value, ref defaultCustomer);
        }

        /// <inheritdoc/>
        public List<string> CustomerList
        {
            get => customerList;

            set => SetValue(value, ref customerList);
        }

        /// <inheritdoc/>
        public bool EditLists
        {
            get => editLists;

            set => SetValue(value, ref editLists);
        }

        /// <inheritdoc/>
        public bool LinkMaterial
        {
            get => linkMaterial;

            set => SetValue(value, ref linkMaterial);
        }

        /// <inheritdoc/>
        public bool LinkWeight
        {
            get => linkWeight;

            set => SetValue(value, ref linkWeight);
        }

        /// <inheritdoc/>
        public bool LinkCost
        {
            get => linkCost;

            set => SetValue(value, ref linkCost);
        }

        /// <inheritdoc/>
        public bool GetNumberFromReference
        {
            get => getNumberFromReference;

            set => SetValue(value, ref getNumberFromReference);
        }

        /// <inheritdoc/>
        public bool GetDescriptionFromReference
        {
            get => getDescriptionFromReference;

            set => SetValue(value, ref getDescriptionFromReference);
        }

        /// <inheritdoc/>
        public bool GetStatusFromReference
        {
            get => getStatusFromReference;

            set => SetValue(value, ref getStatusFromReference);
        }

        /// <inheritdoc/>
        public bool GetCustomerFromReference
        {
            get => getCustomerFromReference;

            set => SetValue(value, ref getCustomerFromReference);
        }

        /// <inheritdoc/>
        public bool GetProjectFromReference
        {
            get => getProjectFromReference;

            set => SetValue(value, ref getProjectFromReference);
        }

        /// <inheritdoc/>
        public bool GetRevisionFromReference
        {
            get => getRevisionFromReference;

            set => SetValue(value, ref getRevisionFromReference);
        }

        /// <inheritdoc/>
        public bool UseConfigurationSpecificProperties
        {
            get => useConfigurationSpecificProperties;

            set => SetValue(value, ref useConfigurationSpecificProperties);
        }

        /// <inheritdoc/>
        public bool SwitchConfigurationsAutomatically
        {
            get => switchConfigurationsAutomatically;

            set => SetValue(value, ref switchConfigurationsAutomatically);
        }

        /// <inheritdoc/>
        public bool DeleteNumberOnNewConfiguration
        {
            get => deleteNumberOnNewConfiguration;

            set => SetValue(value, ref deleteNumberOnNewConfiguration);
        }

        /// <inheritdoc/>
        public bool GenerateNumber
        {
            get => generateNumber;

            set => SetValue(value, ref generateNumber);
        }

        /// <inheritdoc/>
        public bool SetDateCreated
        {
            get => setDateCreated;

            set => SetValue(value, ref setDateCreated);
        }

        /// <inheritdoc/>
        public bool ChangeDocumentName
        {
            get => changeDocumentName;

            set => SetValue(value, ref changeDocumentName);
        }

        /// <inheritdoc/>
        public bool RenameDocumentToNumber
        {
            get => renameDocumentToNumber;

            set => SetValue(value, ref renameDocumentToNumber);
        }

        /// <inheritdoc/>
        public bool RenameDocumentToDescription
        {
            get => renameDocumentToDescription;

            set => SetValue(value, ref renameDocumentToDescription);
        }

        /// <inheritdoc/>
        public bool RenameDocumentToNumberDescription
        {
            get => renameDocumentToNumberDescription;

            set => SetValue(value, ref renameDocumentToNumberDescription);
        }

        /// <inheritdoc/>
        public bool EnablePDMProperites
        {
            get => enablePDMProperties;

            set => SetValue(value, ref enablePDMProperties);
        }

        /// <summary>
        /// Loads the settings from the roaming appdata folder.
        /// </summary>
        /// <returns>The saved settings.</returns>
        public static Settings Load()
        {
            try
            {
                if (File.Exists(SettingsFilePath))
                {
                    DataContractFileSerializer<Settings> serializer = new DataContractFileSerializer<Settings>();
                    return serializer.LoadFile(SettingsFilePath);
                }
                else
                {
                    return new Settings();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return new Settings();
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
