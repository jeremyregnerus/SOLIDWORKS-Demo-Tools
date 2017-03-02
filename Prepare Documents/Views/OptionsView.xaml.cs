using Microsoft.Win32;
using Prepare_Documents.Base;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Prepare_Documents.Views
{
    /// <summary>
    /// Interaction logic for OptionsView.xaml
    /// </summary>
    public partial class OptionsView : Window
    {
        public OptionsView()
        {
            InitializeComponent();
            Top = Properties.Settings.Default.OptionsWindowTop;
            Left = Properties.Settings.Default.OptionsWindowLeft;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Properties.Settings.Default.OptionsWindowTop = Top;
            Properties.Settings.Default.OptionsWindowLeft = Left;
            Properties.Settings.Default.Save();
        }

        private void AcceptChanges(object sender, RoutedEventArgs e)
        {
            Properties.Settings.Default.Save();
            string oldValue = Properties.Settings.Default.Version;

            Reporting.GenerateVersionInfo();

            Close();
        }

        private void CancelChanges(object sender, RoutedEventArgs e)
        {
            Properties.Settings.Default.Reload();
            Close();
        }

        private void ChooseDraftingStandard(object sender, RoutedEventArgs e)
        {
            OpenFileDialog d = new OpenFileDialog() { Filter = "Drafting Standard (*.sldstd)|*.sldstd", Title = "Select Drafting Standard File" };

            if (d.ShowDialog() == true) Properties.Settings.Default.DraftingStandardFile = d.FileName;
        }

        private void ChooseSceneFile(object sender, RoutedEventArgs e)
        {
            OpenFileDialog d = new OpenFileDialog() { Filter = "Scene File (*.p2s)|*.p2s", Title = "Select Scene File" };
            if (d.ShowDialog() == true) Properties.Settings.Default.SceneLocation = d.FileName;
        }
    }
}
