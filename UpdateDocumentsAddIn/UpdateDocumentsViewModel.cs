// <copyright file="UpdateDocumentsViewModel.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Windows;
using JSR.BaseClassLibrary;
using JSR.Serialization;
using Microsoft.Win32;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksTree;
using UpdateDocuments;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Controller logic for Update Documents Addin.
    /// </summary>
    public class UpdateDocumentsViewModel : BaseClass
    {
        private static readonly string SettingsFilePath = Path.Combine(System.Environment.GetFolderPath(System.Environment.SpecialFolder.ApplicationData), "SOLIDWORKS Demo Tools", "update documents settings.xml");
        private static readonly DataContractFileSerializer<Settings> SettingsSerializer = new DataContractFileSerializer<Settings>();

        private DelegateCommand exportSettingsCommand;
        private DelegateCommand importSettingsCommand;
        private DelegateCommand resetSettingsCommand;
        private DelegateCommand selectDraftingStandardCommand;
        private DelegateCommand selectSceneFileCommand;
        private DelegateCommand updateDocumentsCommand;

        private Settings settings = new Settings(AddIn.SolidWorks);

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDocumentsViewModel"/> class.
        /// </summary>
        public UpdateDocumentsViewModel()
        {
            LoadSettings();
        }

        /// <summary>
        /// Gets the Export Settings Command.
        /// </summary>
        public DelegateCommand ExportSettingsCommand { get => exportSettingsCommand ?? (exportSettingsCommand = new DelegateCommand(ExportSettings)); }

        /// <summary>
        /// Gets the Import Settings Command.
        /// </summary>
        public DelegateCommand ImportSettingsCommand { get => importSettingsCommand ?? (importSettingsCommand = new DelegateCommand(ImportSettings)); }

        /// <summary>
        /// Gets the Reset Settings Command.
        /// </summary>
        public DelegateCommand ResetSettingsCommand { get => resetSettingsCommand ?? (resetSettingsCommand = new DelegateCommand(ResetSettings)); }

        /// <summary>
        /// Gets the Select Drafting Standard Command.
        /// </summary>
        public DelegateCommand SelectDraftingStandardCommand { get => selectDraftingStandardCommand ?? (selectDraftingStandardCommand = new DelegateCommand(SelectDraftingStandardFile)); }

        /// <summary>
        /// Gets the Select Scene File Command.
        /// </summary>
        public DelegateCommand SelectSceneFileCommand { get => selectSceneFileCommand ?? (selectSceneFileCommand = new DelegateCommand(SelectSceneFile)); }

        /// <summary>
        /// Gets or sets the Settings for the application.
        /// </summary>
        public Settings Settings
        {
            get => settings;

            set
            {
                if (value != settings)
                {
                    if (settings != null)
                    {
                        settings.PropertyChanged -= SettingsPropertyChanged;
                    }

                    settings = value;

                    if (settings != null)
                    {
                        settings.PropertyChanged += SettingsPropertyChanged;
                    }

                    NotifyPropertyChanged(nameof(Settings));
                }
            }
        }

        /// <summary>
        /// Gets the Tree object for tracking documents.
        /// </summary>
        public Tree Tree { get; } = new Tree();

        /// <summary>
        /// Gets the Update Active Documents command.
        /// </summary>
        public DelegateCommand UpdateDocumentsCommand { get => updateDocumentsCommand ?? (updateDocumentsCommand = new DelegateCommand(UpdateDocuments)); }

        /// <summary>
        /// Exports settings to an xml file.
        /// </summary>
        private void ExportSettings()
        {
            try
            {
                SaveFileDialog dialog = new SaveFileDialog() { Title = "Export Settings", Filter = "XML File|*.xml", FileName = "Update Document Settings" };

                if ((bool)dialog.ShowDialog())
                {
                    SettingsSerializer.SaveFile(Settings, dialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Export Failed", MessageBoxButton.OK);
            }
        }

        /// <summary>
        /// Imports settings from an exported xml file.
        /// </summary>
        private void ImportSettings()
        {
            try
            {
                OpenFileDialog dialog = new OpenFileDialog() { Title = "Import Settings", Filter = "XML File|*.xml" };

                if ((bool)dialog.ShowDialog())
                {
                    Settings = SettingsSerializer.LoadFile(dialog.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"{ex.Message}\nReloading saved settings.", "Import Failed", MessageBoxButton.OK);
                LoadSettings();
            }
        }

        /// <summary>
        /// Loads the settings for the addin.
        /// </summary>
        private void LoadSettings()
        {
            try
            {
                Settings = File.Exists(SettingsFilePath) ? SettingsSerializer.LoadFile(SettingsFilePath) : new Settings(AddIn.SolidWorks);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                Settings = new Settings(AddIn.SolidWorks);
            }
        }

        /// <summary>
        /// Resets the settings to their defaults.
        /// </summary>
        private void ResetSettings()
        {
            Settings = new Settings(AddIn.SolidWorks);
            SaveSettings();
        }

        /// <summary>
        /// Saves the settings for the addin.
        /// </summary>
        private void SaveSettings()
        {
            try
            {
                if (!Directory.Exists(Path.GetDirectoryName(SettingsFilePath)))
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(SettingsFilePath));
                }

                Settings.AcceptChanges();
                SettingsSerializer.SaveFile(Settings, SettingsFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        /// <summary>
        /// Enables selecting a drafting standard file.
        /// </summary>
        private void SelectDraftingStandardFile()
        {
            OpenFileDialog dialog = new OpenFileDialog { Title = "Select Drafting Standard", Filter = "SolidWorks Drafting Standard (*.sldstd)|*.sldstd" };
            if ((bool)dialog.ShowDialog())
            {
                Settings.DraftingStandardLocation = dialog.FileName;
            }
        }

        /// <summary>
        /// Enables selecting a scene file.
        /// </summary>
        private void SelectSceneFile()
        {
            OpenFileDialog dialog = new OpenFileDialog { Title = "Select Scene File", Filter = "SolidWorks Scene (*.p2s)|*.p2s" };
            if ((bool)dialog.ShowDialog())
            {
                Settings.SceneFileLocation = dialog.FileName;
            }
        }

        /// <summary>
        /// Called whenever the settings for the document are changed.
        /// </summary>
        private void SettingsPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            SaveSettings();
        }

        /// <summary>
        /// Update all of the active documents in SolidWorks.
        /// </summary>
        private void UpdateDocuments()
        {
            DateTime startTime = DateTime.Now;

            if (AddIn.SolidWorks.GetDocumentCount() == 0)
            {
                return;
            }

            List<string> fileNames = new List<string>();

            foreach (ModelDoc2 model in AddIn.SolidWorks.GetDocuments())
            {
                if (model.Visible && (model.GetType() == (int)swDocumentTypes_e.swDocPART || model.GetType() == (int)swDocumentTypes_e.swDocASSEMBLY))
                {
                    fileNames.Add(model.GetPathName());
                }
            }

            Update update = new Update(AddIn.SolidWorks, settings);

            update.UpdateFiles(fileNames);

            Reporting.GenerateReport(startTime, DateTime.Now, update.ProcessedDocuments);
        }
    }
}
