using System.Windows;
using System.Windows.Controls;

namespace SOLIDWORKS_Property_Manager.Options
{
    /// <summary>
    /// Interaction logic for OptionsView.xaml
    /// </summary>
    public partial class OptionsView : Window
    {
        public OptionsView(string tabToShow)
        {
            InitializeComponent();

            foreach (TabItem tab in tabs.Items)
            {
                if (tab.Header.ToString() == tabToShow)
                {
                    tabs.SelectedItem = tab;
                    break;
                }
            }

            Left = Properties.Settings.Default.OptionsWindowLocation.X;
            Top = Properties.Settings.Default.OptionsWindowLocation.Y;
        }

        private void SaveSettings(object sender, RoutedEventArgs e)
        {
            Properties.Settings.Default.Save();
            RequestClose();
        }

        private void CancelSettings(object sender, RoutedEventArgs e)
        {
            Properties.Settings.Default.Reload();
            RequestClose();
        }

        private void RequestClose()
        {
            Properties.Settings.Default.OptionsWindowLocation = new System.Drawing.Point((int)Left, (int)Top);
            Properties.Settings.Default.Save();
            Close();
        }
    }
}
