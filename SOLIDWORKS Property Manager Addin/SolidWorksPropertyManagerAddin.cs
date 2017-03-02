using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swpublished;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swcommands;
using SolidWorksTools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.InteropServices;
using System.IO;
using System.Reflection;
using System.Diagnostics;

namespace SOLIDWORKS_Property_Manager_Addin
{

    [Guid("51821ADA-30CD-4071-A694-595EAC536F1C")]
    [ComVisible(true)]
    [SwAddin(Description = "Create and Modify specific Custom Property information", Title = "SolidWorks Custom Properties", LoadAtStartup = true)]
    public class SolidWorksPropertyManagerAddin : ISwAddin
    {

        #region Fields

        SldWorks swApp;
        int swCookie;

        TaskpaneView swTaskPaneView;
        TaskPaneHost taskPaneHost;
        PropertyTaskPaneView view;
        PropertyTaskPaneViewModel viewModel;

        #endregion Fields

        #region ComRegistration

        [ComRegisterFunction]
        public static void ComRegister(Type t)
        {
            SwAddinAttribute swAddinAttr = null;

            foreach (System.Attribute attr in t.GetCustomAttributes(true))
            {
                if (attr is SwAddinAttribute)
                {
                    swAddinAttr = (SwAddinAttribute)attr;
                    break;
                }
            }


            try
            {
                Microsoft.Win32.RegistryKey hklm = Microsoft.Win32.Registry.LocalMachine;
                Microsoft.Win32.RegistryKey hkcu = Microsoft.Win32.Registry.CurrentUser;

                string keyName = "SOFTWARE\\SolidWorks\\AddIns\\{" + t.GUID.ToString() + "}";

                Microsoft.Win32.RegistryKey addInKey = hklm.CreateSubKey(keyName);

                addInKey.SetValue(null, 0);
                addInKey.SetValue("Description", swAddinAttr.Description);
                addInKey.SetValue("Title", swAddinAttr.Title);

                keyName = "Software\\SolidWorks\\AddInsStartup\\{" + t.GUID.ToString() + "}";
                addInKey = hkcu.CreateSubKey(keyName);
                addInKey.SetValue(null, Convert.ToInt32(swAddinAttr.LoadAtStartup), Microsoft.Win32.RegistryValueKind.DWord);
            }
            catch (NullReferenceException n)
            {
                Console.WriteLine("There was a problem registering this dll: swAddinAttr is null. \n\"" + n.Message + "\"");
                System.Windows.MessageBox.Show("There was a problem registering this dll: swAddinAttr is null.\n\"" + n.Message + "\"");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                System.Windows.MessageBox.Show("There was a problem registering the function: \n\"" + e.Message + "\"");
            }
        }

        [ComUnregisterFunction]
        public static void ComUnregister(Type t)
        {
            try
            {
                Microsoft.Win32.RegistryKey hklm = Microsoft.Win32.Registry.LocalMachine;
                Microsoft.Win32.RegistryKey hkcu = Microsoft.Win32.Registry.CurrentUser;

                string keyname = "SOFTWARE\\SolidWorks\\Addins\\{" + t.GUID.ToString() + "}";
                hklm.DeleteSubKey(keyname);

                keyname = "Software\\SolidWorks\\AddInsStartup\\{" + t.GUID.ToString() + "}";
                hkcu.DeleteSubKey(keyname);
            }
            catch (NullReferenceException nl)
            {
                Console.WriteLine("There was a problem unregistering this dll: " + nl.Message);
                System.Windows.MessageBox.Show("There was a problem unregistering this dll: \n\"" + nl.Message + "\"");
            }
            catch (Exception e)
            {
                Console.WriteLine("There was a problem unregistering this dll: " + e.Message);
                System.Windows.MessageBox.Show("There was a problem unregistering this dll: \n\"" + e.Message + "\"");
            }
        }

        #endregion ComRegistration

        #region SolidWorks Connectors

        public bool ConnectToSW(object ThisSW, int Cookie)
        {
            swApp = (SldWorks)ThisSW;
            swCookie = Cookie;

            if (!swApp.SetAddinCallbackInfo2(0, this, swCookie)) return false;

            return CreateTaskPane();
        }

        public bool DisconnectFromSW()
        {
            bool allPassed = RemoveTaskPane();

            swApp = null;
            GC.Collect();

            return allPassed;
        }

        #endregion SolidWorks Connectors

        #region User Interface

        private bool CreateTaskPane()
        {
            try
            {
                string title = "Custom Properties";

#if DEBUG
                title = "***" +  title + " DEBUG BUILD***";
#endif

                swTaskPaneView = swApp.CreateTaskpaneView2(Path.GetDirectoryName(Assembly.GetCallingAssembly().Location) + "\\Icons\\page_edit.bmp", title);
                taskPaneHost = (TaskPaneHost)swTaskPaneView.AddControl(TaskPaneHost.TASKPANEHOSTNAME, "");

                viewModel = new PropertyTaskPaneViewModel();
                view = new PropertyTaskPaneView();
                view.DataContext = viewModel;
                taskPaneHost.View = view;

                swApp.ActiveModelDocChangeNotify += SwApp_ActiveModelDocChangeNotify;
                SwApp_ActiveModelDocChangeNotify();

                return true;
            }
            catch (Exception ex)
            {
                Debug.Print(ex.Message);
                swApp.SendMsgToUser2(ex.Message, (int)swMessageBoxIcon_e.swMbWarning, (int)swMessageBoxBtn_e.swMbOk);
                return false;
            }
        }

        private bool RemoveTaskPane()
        {
            try
            {
                swApp.ActiveModelDocChangeNotify -= SwApp_ActiveModelDocChangeNotify;

                taskPaneHost = null;

                viewModel.SwModelDoc = null;
                viewModel = null;
                view = null;

                swTaskPaneView.DeleteView();
                Marshal.ReleaseComObject(swTaskPaneView);
                swTaskPaneView = null;

                return true;
            }
            catch (Exception ex)
            {
                Debug.Print(ex.Message);
                swApp.SendMsgToUser2(ex.Message, (int)swMessageBoxIcon_e.swMbWarning, (int)swMessageBoxBtn_e.swMbOk);
                return false;
            }
        }

        #endregion User Interface

        #region Event Handling

        private int SwApp_ActiveModelDocChangeNotify()
        {
            viewModel.SwModelDoc = (ModelDoc2)swApp.ActiveDoc;

            return 1;
        }

        #endregion Event Handling

    }
}
