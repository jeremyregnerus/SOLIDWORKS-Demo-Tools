// <copyright file="SerialNumberGenerator.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Runtime.InteropServices;
using EPDM.Interop.epdm;
using JSR.NumberGenerator;

namespace EPDMSerialNumber
{
    /// <summary>
    /// Provides serial number generation for SOLIDWORKS EPDM.
    /// </summary>
    [Guid("657D8783-5055-43C4-A365-AD1BD00AEB02")]
    [ComVisible(true)]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1062:Validate arguments of public methods", Justification = "Objects provided by SOLIDWORKS EPDM")]
    public class SerialNumberGenerator : IEdmAddIn5
    {
        /// <inheritdoc/>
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

        /// <inheritdoc/>
        public void OnCmd(ref EdmCmd poCmd, ref EdmCmdData[] ppoData)
        {
            int index = ppoData.GetLowerBound(0);
            int last = ppoData.GetUpperBound(0);

            if (index <= last)
            {
                long serialNumber = SerialNumber.GetSerialNumber();

                while (index <= last)
                {
                    ppoData[index].mbsStrData1 = SerialNumber.GetFormattedSerialNumber(serialNumber);
                    serialNumber = SerialNumber.IncrementSerialNumber(serialNumber);
                    index++;
                }
            }
        }
    }
}
