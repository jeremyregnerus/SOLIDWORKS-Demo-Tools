using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EPDM.Interop.epdm;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace EPDMSerialNumber
{
    [Guid("657D8783-5055-43C4-A365-AD1BD00AEB02"), ComVisible(true)]
    public class SerialNumberGenerator : IEdmAddIn5
    {
        const int secondsInAMinute = 60;
        const int secondsInAnHour = 3600;
        const int secondsInADay = 86400;
        const int secondsInAYear = 31622400;

        public void GetAddInInfo(ref EdmAddInInfo poInfo, IEdmVault5 poVault, IEdmCmdMgr5 poCmdMgr)
        {
            poInfo.mbsAddInName = "Serial Number Generator";
            poInfo.mbsCompany = "SolidWorks";
            poInfo.mbsDescription = "Generate a unique serial number using the current second of the year";
            poInfo.mlAddInVersion = 1;

            poInfo.mlRequiredVersionMajor = 15;
            poInfo.mlRequiredVersionMinor = 0;

            poCmdMgr.AddHook(EdmCmdType.EdmCmd_SerialNo);
        }

        public void OnCmd(ref EdmCmd poCmd, ref EdmCmdData[] ppoData)
        {
            int index = ppoData.GetLowerBound(0);
            int last = ppoData.GetUpperBound(0);

            if (index <= last)
            {
                DateTime date = DateTime.UtcNow;

                while (index <= last)
                {
                    ppoData[index].mbsStrData1 = NumberGenerator.SerialNumberGenerator.GetSerialNumberFromSecondOfYear(date);
                    date.AddSeconds(1);
                    index++;
                }
            }
        }
    }
}
