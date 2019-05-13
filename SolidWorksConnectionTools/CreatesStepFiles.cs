using SolidWorks.Interop.sldworks;
using System;

namespace SolidWorksConnectionTools
{
    class CreatesStepFiles
    {
        public SldWorks GetSolidWorks()
        {
            try
            {
                SldWorks swApp = (SldWorks)Activator.CreateInstance(Type.GetTypeFromProgID("SldWorks.Application"));

                if (swApp == null) throw new Exception("Failed to get SolidWorks");

                swApp.Visible = true;

                return swApp;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
