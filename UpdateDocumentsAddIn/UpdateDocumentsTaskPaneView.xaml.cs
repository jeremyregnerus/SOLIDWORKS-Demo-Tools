using Microsoft.Win32;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorksConnectionTools;
using SolidWorksUpdater;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Interaction logic for UpdateDocumentsTaskPaneView.xaml
    /// </summary>
    public partial class UpdateDocumentsTaskPaneView : UserControl
    {
        public UpdateDocumentsTaskPaneView(SldWorks swApp)
        {
            this.swApp = swApp;
            swConnector = new SolidWorksConnector(swApp);
            updater = new Updater(swConnector, Properties.Settings.Default.Options);

            InitializeComponent();
        }

        #region Fields

        SldWorks swApp;
        Updater updater;
        SolidWorksConnector swConnector;

        #endregion

        #region Commands

        private void SelectDraftingStandardFile(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog { Title = "Select Drafting Standard", Filter = "SolidWorks Drafting Standard (*.sldstd)|*.sldstd", Multiselect = false };
            if ((bool)dialog.ShowDialog()) Properties.Settings.Default.Options.DraftingStandardFile = dialog.FileName;
        }

        private void SelectSceneFile(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog { Title = "Select Scene File", Filter = "SolidWorks Scene (*.p2s)|*.p2s", Multiselect = false };
            if ((bool)dialog.ShowDialog()) Properties.Settings.Default.Options.SceneFile = dialog.FileName;
        }

        private void UpdateDocuments(object sender, RoutedEventArgs e)
        {
            ModelDoc2 swModel = swApp.ActiveDoc;
            if (swModel == null) return;

            Properties.Settings.Default.Save();

            updater.Options = Properties.Settings.Default.Options;
            updater.UpdateModel(swModel, swModel.ConfigurationManager.ActiveConfiguration.Name);
        }

        #endregion

    }
}
