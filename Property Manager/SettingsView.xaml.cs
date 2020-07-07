// <copyright file="SettingsView.xaml.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Windows;
using System.Windows.Controls;

namespace PropertyManager
{
    /// <summary>
    /// Interaction logic for SettingsView.xaml.
    /// </summary>
    public partial class SettingsView : Window
    {
        private Settings settings;

        /// <summary>
        /// Initializes a new instance of the <see cref="SettingsView"/> class.
        /// </summary>
        /// <param name="settings">Settings object to control.</param>
        /// <param name="tabToActivate">Name of the tab to activate when opening the settings.</param>
        public SettingsView(ref Settings settings, string tabToActivate)
        {
            if (settings is null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            InitializeComponent();

            this.settings = settings;
            DataContext = this.settings;

            ActivateTab(tabToActivate);
        }

        /// <summary>
        /// Activates a specific tab in the settings menu.
        /// </summary>
        /// <param name="tabName">Name of the tab to activate.</param>
        public void ActivateTab(string tabName)
        {
            foreach (TabItem tab in tabs.Items)
            {
                if (tab.Name == tabName)
                {
                    tabs.SelectedItem = tab;
                    break;
                }
            }
        }

        private void SaveSettings(object sender, RoutedEventArgs e)
        {
            Settings.Save(settings);
            Close();
        }

        private void DiscardSettings(object sender, RoutedEventArgs e)
        {
            settings = Settings.Load();
            Close();
        }
    }
}
