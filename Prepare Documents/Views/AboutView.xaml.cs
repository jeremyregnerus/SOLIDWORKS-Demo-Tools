using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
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
    /// Interaction logic for AboutView.xaml
    /// </summary>
    public partial class AboutView : Window
    {
        public AboutView()
        {
            Assembly app = Assembly.GetExecutingAssembly();

            AssemblyTitle = ((AssemblyTitleAttribute)app.GetCustomAttribute(typeof(AssemblyTitleAttribute))).Title;
            ProductName = ((AssemblyProductAttribute)app.GetCustomAttribute(typeof(AssemblyProductAttribute))).Product;
            Copyright = ((AssemblyCopyrightAttribute)app.GetCustomAttribute(typeof(AssemblyCopyrightAttribute))).Copyright;
            Company = ((AssemblyCompanyAttribute)app.GetCustomAttribute(typeof(AssemblyCompanyAttribute))).Company;
            Description = ((AssemblyDescriptionAttribute)app.GetCustomAttribute(typeof(AssemblyDescriptionAttribute))).Description;
            Version = app.GetName().Version.ToString();

            InitializeComponent();
        }

        public string AssemblyTitle { get; }

        public string ProductName { get; }

        public string Copyright { get; }

        public string Company { get; }

        public string Description { get; }

        public string Version { get; }

        private void Okay(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
