using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swpublished;
using SolidWorksTools;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace UpdateDocumentsAddIn
{
    [Guid("CB29CAD4-8B80-43C0-A7E7-CB774B25E3B7")]
    [ComVisible(true)]
    [SwAddin(Description = "Update SOLIDWORKS Documents", Title = "Update SOLIDWORKS Documents", LoadAtStartup = true)]
    public class UpdateDocuments : ISwAddin
    {

        #region Fields

        SldWorks swApp;

        int swCookie;

        TaskpaneView swTaskPaneView;
        TaskPaneHost taskPaneHost;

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
            if (Properties.Settings.Default.Options == null) Properties.Settings.Default.Options = new SolidWorksUpdater.UpdateOptions();

            swApp = (SldWorks)ThisSW;

            swCookie = Cookie;

            if (!swApp.SetAddinCallbackInfo2(0, this, swCookie)) return false;

            return CreateTaskPane();
        }

        public bool DisconnectFromSW()
        {
            bool allPassed = RemoveTaskPane();

            Properties.Settings.Default.Save();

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
                string version;

#if DEBUG
                version = "Debug";
#else
                version = "Release";
#endif

                swTaskPaneView = swApp.CreateTaskpaneView2(Path.GetDirectoryName(Assembly.GetCallingAssembly().Location) + "\\Icons\\UpdateSolidWorks.bmp", "Update Assemblies - " + version);
                taskPaneHost = (TaskPaneHost)swTaskPaneView.AddControl(TaskPaneHost.TASKPANEHOSTNAME, "");

                taskPaneHost.View = new UpdateDocumentsTaskPaneView(swApp);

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
                taskPaneHost = null;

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

    }
}
