using NumberGenerator;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swpublished;
using SolidWorksTools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace SOLIDWORKS_Serial_Number_Addin
{
    [Guid("104397F5-EA43-4B74-836E-1264B6FC31F1")]
    [ComVisible(true)]
    [SwAddin(Description = "Generates a serial number for the active document and sets the title", Title = "SolidWorks Serial Number Generator", LoadAtStartup = true)]
    public class SolidWorksSerialNumber : ISwAddin
    {

        #region Fields

        SldWorks swApp;
        int swCookie;

        #endregion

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
                //System.Windows.MessageBox.Show("There was a problem registering this dll: swAddinAttr is null.\n\"" + n.Message + "\"");
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                //System.Windows.MessageBox.Show("There was a problem registering the function: \n\"" + e.Message + "\"");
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
                //System.Windows.MessageBox.Show("There was a problem unregistering this dll: \n\"" + nl.Message + "\"");
            }
            catch (Exception e)
            {
                Console.WriteLine("There was a problem unregistering this dll: " + e.Message);
                //System.Windows.MessageBox.Show("There was a problem unregistering this dll: \n\"" + e.Message + "\"");
            }
        }

        #endregion ComRegistration

        #region SolidWorks Connectors

        public bool ConnectToSW(object ThisSW, int Cookie)
        {
            swApp = (SldWorks)ThisSW;
            swCookie = Cookie;

            if (!swApp.SetAddinCallbackInfo2(0, this, swCookie)) return false;

            //swApp.ActiveModelDocChangeNotify += SwApp_ActiveModelDocChangeNotify;
            swApp.FileNewNotify += SwApp_FileNewNotify;
            swApp.FileNewNotify2 += SwApp_FileNewNotify2;

            return true;
        }

        public bool DisconnectFromSW()
        {
            //swApp.ActiveModelDocChangeNotify -= SwApp_ActiveModelDocChangeNotify;
            swApp.FileNewNotify -= SwApp_FileNewNotify;
            swApp.FileNewNotify2 -= SwApp_FileNewNotify2;

            swApp = null;
            GC.Collect();

            return true;
        }

        private int SwApp_FileNewNotify(object NewDoc, int DocType)
        {
            swApp.SendMsgToUser2("File New Notify Raised/nDocument Type: " + DocType.ToString(), (int)swMessageBoxIcon_e.swMbInformation, (int)swMessageBoxBtn_e.swMbOk);
            return 1;
        }

        private int SwApp_FileNewNotify2(object NewDoc, int DocType, string TemplateName)
        {
            swApp.SendMsgToUser2("File New Notify Raised/nDocument Type: " + DocType.ToString(), (int)swMessageBoxIcon_e.swMbInformation, (int)swMessageBoxBtn_e.swMbOk);
            throw new NotImplementedException();
        }

        #endregion SolidWorks Connectors

        #region Event Handling

        private int SwApp_ActiveModelDocChangeNotify()
        {
            ModelDoc2 swModel = swApp.ActiveDoc;
            if (swModel == null) return 1;

            CustomPropertyManager swCustomProperties = swModel.Extension.CustomPropertyManager[string.Empty];

            string value;
            string resolvedValue;
            bool wasResolved;

            swCustomInfoGetResult_e result = (swCustomInfoGetResult_e)swCustomProperties.Get5("Number", true, out value, out resolvedValue, out wasResolved);

            if (!string.IsNullOrEmpty(value)) return 1;

            value = SerialNumberGenerator.GetSerialNumberFromSecondOfYear();
            swModel.SetTitle2(value);

            swCustomProperties.Add3("Number", (int)swCustomInfoType_e.swCustomInfoText, value, (int)swCustomPropertyAddOption_e.swCustomPropertyDeleteAndAdd);


            return 1;
        }

        #endregion Event Handling

    }
}
