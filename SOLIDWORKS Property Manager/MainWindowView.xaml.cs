using BaseObjects;
using System.Windows;

namespace SOLIDWORKS_Property_Manager
{
    /// <summary>
    /// Interaction logic for MainWindowView.xaml
    /// </summary>
    public partial class MainWindowView : Window
    {
        public MainWindowView(ViewModelBase viewModel)
        {
            InitializeComponent();

            viewModel.RequestViewCloseEvent += (s, e) => Close();

            DataContext = viewModel;

            Left = Properties.Settings.Default.MainWindowLocation.X;
            Top = Properties.Settings.Default.MainWindowLocation.Y;
        }

        private void Window_Closing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            Properties.Settings.Default.MainWindowLocation = new System.Drawing.Point((int)Left, (int)Top);
            Properties.Settings.Default.Save();
        }
    }
}
