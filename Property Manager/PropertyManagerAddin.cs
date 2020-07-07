// <copyright file="PropertyManagerAddin.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swpublished;
using SolidWorksTools;

namespace PropertyManager
{
    /// <summary>
    /// Provides connection to SolidWorks as an addin.
    /// </summary>
    [Guid("51821ADA-30CD-4071-A694-595EAC536F1C")]
    [ComVisible(true)]
    [SwAddin(Description = "Create and Modify specific Custom Property information", Title = "SolidWorks Custom Property Manager", LoadAtStartup = true)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1062:Validate arguments of public methods", Justification = "Addin will recieve values from SOLIDWORKS")]
    public class PropertyManagerAddin : ISwAddin
    {
        // this integer is provided by SolidWorks to identify this addin.
        private int swCookie;

        // the task pane create by this addin within SolidWorks.
        private TaskpaneView swTaskPaneView;

        // the host control that contains the wpf user control within the task pane view.
        private TaskPaneHost taskPaneHost;

        /// <summary>
        /// Gets the SolidWorks Application this addin is referencing.
        /// </summary>
        public static SldWorks SwApp { get; private set; }

        /// <summary>
        /// Registers this addin with COM.
        /// </summary>
        /// <param name="t">Type to register.</param>
        [ComRegisterFunction]
        public static void ComRegister(Type t)
        {
            SwAddinAttribute swAttr = null;

            foreach (System.Attribute attribute in t.GetCustomAttributes(true))
            {
                if (attribute is SwAddinAttribute a)
                {
                    swAttr = a;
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
                addInKey.SetValue("Description", swAttr.Description);
                addInKey.SetValue("Title", swAttr.Title);

                keyName = "Software\\SolidWorks\\AddInsStartup\\{" + t.GUID.ToString() + "}";
                addInKey = hkcu.CreateSubKey(keyName);
                addInKey.SetValue(null, Convert.ToInt32(swAttr.LoadAtStartup), Microsoft.Win32.RegistryValueKind.DWord);
            }
            catch (NullReferenceException nre)
            {
                Console.WriteLine("There was a problem registering this dll: swAddinAttr is null. \n\"" + nre.Message + "\"");
                MessageBox.Show("There was a problem registering this dll: swAddinAttr is null.\n\"" + nre.Message + "\"");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                MessageBox.Show("There was a problem registering the function: \n\"" + e.Message + "\"");
            }
        }

        /// <summary>
        /// Unregisters this addin from COM.
        /// </summary>
        /// <param name="t">Type to unregister.</param>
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
                MessageBox.Show("There was a problem unregistering this dll: \n\"" + nl.Message + "\"");
            }
            catch (Exception e)
            {
                Console.WriteLine("There was a problem unregistering this dll: " + e.Message);
                MessageBox.Show("There was a problem unregistering this dll: \n\"" + e.Message + "\"");
            }
        }

        /// <inheritdoc/>
        public bool ConnectToSW(object ThisSW, int Cookie)
        {
            SwApp = (SldWorks)ThisSW;
            swCookie = Cookie;

            if (!SwApp.SetAddinCallbackInfo2(0, this, swCookie))
            {
                return false;
            }

            return CreateTaskPane();
        }

        /// <inheritdoc/>
        public bool DisconnectFromSW()
        {
            bool taskPaneRemoved = RemoveTaskPane();

            SwApp = null;
            GC.Collect();

            return taskPaneRemoved;
        }

        private bool CreateTaskPane()
        {
            try
            {
                string title = "Custom Properties";

#if DEBUG
                title += " ***DEBUG***";
#endif

                swTaskPaneView = SwApp.CreateTaskpaneView2(Path.GetDirectoryName(Assembly.GetCallingAssembly().Location) + "\\Icons\\page_edit.bmp", title);
                taskPaneHost = (TaskPaneHost)swTaskPaneView.AddControl(TaskPaneHost.TASKPANEHOSTNAME, string.Empty);

                taskPaneHost.View = new TaskPaneView(new TaskPaneViewModel(SwApp));

                return true;
            }
            catch (Exception e)
            {
                Debug.Print(e.Message);
                SwApp.SendMsgToUser2(e.Message, (int)swMessageBoxIcon_e.swMbWarning, (int)swMessageBoxBtn_e.swMbOk);
                return false;
            }
        }

        private bool RemoveTaskPane()
        {
            try
            {
                // release the window host control containing the wpf control.
                taskPaneHost.View = null;
                taskPaneHost = null;

                // remove the task pane view from SolidWorks.
                swTaskPaneView.DeleteView();
                Marshal.ReleaseComObject(swTaskPaneView);
                swTaskPaneView = null;

                return true;
            }
            catch (Exception e)
            {
                Debug.Print(e.Message);
                SwApp.SendMsgToUser2(e.Message, (int)swMessageBoxIcon_e.swMbWarning, (int)swMessageBoxBtn_e.swMbOk);
                return false;
            }
        }
    }
}
