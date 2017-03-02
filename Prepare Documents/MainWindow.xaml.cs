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

namespace Prepare_Documents
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            Top = Properties.Settings.Default.MainWindowTop;
            Left = Properties.Settings.Default.MainWindowLeft;

            Height = Properties.Settings.Default.MainWindowHeight;
            Width = Properties.Settings.Default.MainWindowWidth;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Properties.Settings.Default.MainWindowTop = Top;
            Properties.Settings.Default.MainWindowLeft = Left;

            Properties.Settings.Default.MainWindowHeight = Height;
            Properties.Settings.Default.MainWindowWidth = Width;

            Properties.Settings.Default.Save();
        }

        private void CloseApplication(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void ShowAbout(object sender, RoutedEventArgs e)
        {
            Views.AboutView v = new Views.AboutView();
            v.ShowDialog();
        }
    }
}
