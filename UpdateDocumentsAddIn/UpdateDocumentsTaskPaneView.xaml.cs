using Microsoft.Win32;
using SolidWorks.Interop.sldworks;
using System.Windows;
using System.Windows.Controls;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Interaction logic for UpdateDocumentsTaskPaneView.xaml
    /// </summary>
    public partial class UpdateDocumentsTaskPaneView : UserControl
    {
        public UpdateDocumentsTaskPaneView(SldWorks swApp)
        {
            DataContext = new UpdateDocumentsViewModel(swApp);
            InitializeComponent();
        }

        #region Commands

        private void SelectDraftingStandardFile(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog { Title = "Select Drafting Standard", Filter = "SolidWorks Drafting Standard (*.sldstd)|*.sldstd", Multiselect = false };
            if ((bool)dialog.ShowDialog()) Properties.Settings.Default.DraftingStandardFile = dialog.FileName;
        }

        private void SelectSceneFile(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog { Title = "Select Scene File", Filter = "SolidWorks Scene (*.p2s)|*.p2s", Multiselect = false };
            if ((bool)dialog.ShowDialog()) Properties.Settings.Default.SceneFile = dialog.FileName;
        }

        #endregion

    }
}
