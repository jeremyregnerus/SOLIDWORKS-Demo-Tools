using SolidWorks.Interop.sldworks;
using System;
using System.Runtime.InteropServices;
using System.Windows;

namespace SOLIDWORKS_Property_Manager
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private void Application_Startup(object sender, StartupEventArgs eventArgs)
        {
            try
            {
                SldWorks swApp = (SldWorks)Marshal.GetActiveObject("SldWorks.Application");

                if (swApp == null)
                {
                    ConnectionFailed("Could not connect to SolidWorks");
                    return;
                }

                ModelDoc2 swModelDoc = swApp.ActiveDoc;

                if (swModelDoc == null)
                {
                    ConnectionFailed("Could not get an active document");
                    return;
                }

                if (swModelDoc.GetType() < 1 || swModelDoc.GetType() > 3)
                {
                    ConnectionFailed("Active document is not a Part, Assembly or Drawing");
                    return;
                }

                MainWindowView view = new MainWindowView(new MainWindowViewModel(swModelDoc));
                view.ShowDialog();
            }
            catch (Exception)
            {
                ConnectionFailed("Failed to Connect to SolidWorks");
            }
        }

        private void ConnectionFailed(string message)
        {
            MessageBox.Show(message, "Connection Failed", MessageBoxButton.OK, MessageBoxImage.Error);
            Current.Shutdown();
        }
    }
}
