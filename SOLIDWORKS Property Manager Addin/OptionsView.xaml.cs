using System.Windows;
using System.Windows.Controls;

namespace SOLIDWORKS_Property_Manager_Addin
{
    /// <summary>
    /// Interaction logic for OptionsView.xaml
    /// </summary>
    public partial class OptionsView : Window
    {
        public OptionsView(string tabToShow)
        {
            InitializeComponent();

            Left = Properties.Settings.Default.OptionsViewLocation.X;
            Top = Properties.Settings.Default.OptionsViewLocation.Y;

            if (Left == 0 && Top == 0)
            {
                WindowStartupLocation = WindowStartupLocation.CenterScreen;
            }

            ShowTab(tabToShow);
        }

        public void ShowTab(string tabToShow)
        {
            foreach (TabItem tab in tabs.Items)
            {
                if (tab.Name == tabToShow)
                {
                    tabs.SelectedItem = tab;
                    break;
                }
            }
        }

        private void SaveSettings(object sender, RoutedEventArgs e)
        {
            Properties.Settings.Default.Save();
            Close();
        }

        private void CancelSettings(object sender, RoutedEventArgs e)
        {
            Properties.Settings.Default.Reload();
            Close();
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Properties.Settings.Default.OptionsViewLocation = new System.Drawing.Point((int)Left, (int)Top);
            Properties.Settings.Default.Save();
        }
    }
}
