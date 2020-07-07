// <copyright file="SelectConfiguration.xaml.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Interaction logic for SelectConfigurationView.xaml.
    /// </summary>
    public partial class SelectConfiguration : Window, INotifyPropertyChanged
    {
        private string documentName;
        private string selectedConfiguration;

        /// <summary>
        /// Initializes a new instance of the <see cref="SelectConfiguration"/> class.
        /// </summary>
        /// <param name="documentName">Name of the document to select the configuration from.</param>
        /// <param name="configurationNames">A list of available configurations.</param>
        public SelectConfiguration(string documentName, IEnumerable<string> configurationNames)
        {
            DocumentName = documentName;
            ConfigurationNames = new List<string>(configurationNames);
            InitializeComponent();
        }

        /// <inheritdoc/>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Gets or sets the Document's name.
        /// </summary>
        public string DocumentName
        {
            get => documentName;

            set
            {
                documentName = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(documentName)));
            }
        }

        /// <summary>
        /// Gets a list of configuration names to choose from.
        /// </summary>
        public List<string> ConfigurationNames { get; }

        /// <summary>
        /// Gets or sets the selected configuration name.
        /// </summary>
        public string SelectedConfiguration
        {
            get => selectedConfiguration;

            set
            {
                selectedConfiguration = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedConfiguration)));
            }
        }

        private void AcceptChanges(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void CancelChanges(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
