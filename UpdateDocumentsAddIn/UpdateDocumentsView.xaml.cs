// <copyright file="UpdateDocumentsView.xaml.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using SolidWorks.Interop.sldworks;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Interaction logic for UpdateDocumentsTaskPaneView.xaml.
    /// </summary>
    public partial class UpdateDocumentsView : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDocumentsView"/> class.
        /// </summary>
        /// <param name="swApp">The active SolidWorks application.</param>
        public UpdateDocumentsView(SldWorks swApp)
        {
            DataContext = new UpdateDocumentsViewModel(swApp);
            InitializeComponent();
        }

        private void SelectDraftingStandardFile(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog { Title = "Select Drafting Standard", Filter = "SolidWorks Drafting Standard (*.sldstd)|*.sldstd", Multiselect = false };
            if ((bool)dialog.ShowDialog())
            {
                Properties.Settings.Default.DraftingStandardFile = dialog.FileName;
            }
        }

        private void SelectSceneFile(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog { Title = "Select Scene File", Filter = "SolidWorks Scene (*.p2s)|*.p2s", Multiselect = false };
            if ((bool)dialog.ShowDialog())
            {
                Properties.Settings.Default.SceneFile = dialog.FileName;
            }
        }
    }
}
