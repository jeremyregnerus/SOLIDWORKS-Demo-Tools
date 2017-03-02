using System;
using System.Collections.Generic;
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
using SolidWorks.Interop.swdocumentmgr;
using Prepare_Documents.Base;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Prepare_Documents.Views
{
    /// <summary>
    /// Interaction logic for SelectConfigurationView.xaml
    /// </summary>
    public partial class SelectConfigurationView : Window, INotifyPropertyChanged
    {

        public SelectConfigurationView(string documentName, IEnumerable<string> configurationNames)
        {
            DocumentName = documentName;
            ConfigurationNames = new ObservableCollection<string>(configurationNames);
            InitializeComponent();
        }

        #region Properties

        string documentName;

        public string DocumentName
        {
            get { return documentName; }
            set
            {
                documentName = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(documentName)));
            }
        }

        public ObservableCollection<string> ConfigurationNames { get; }

        string selectedConfiguration;

        public string SelectedConfiguration
        {
            get { return selectedConfiguration; }
            set
            {
                selectedConfiguration = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(SelectedConfiguration)));
            }
        }

        #endregion

        #region User Interface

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

        #endregion

        #region Change Notification

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

    }
}
