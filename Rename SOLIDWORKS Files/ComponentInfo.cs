using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swconst;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rename_SOLIDWORKS_Files
{
    public class ComponentInfo
    {
        private readonly string number = string.Empty;

        public ComponentInfo(Component2 component)
        {
            if (component.IsLoaded())
            {
                SelectionId = component.GetSelectByIDString();

                OriginalName = Path.GetFileNameWithoutExtension(component.GetPathName());

                ModelDoc2 modelDoc = (ModelDoc2)component.GetModelDoc2();

                if (modelDoc != null)
                {
                    CustomPropertyManager customPropertyManager = modelDoc.Extension.CustomPropertyManager[string.Empty];

                    if (customPropertyManager != null)
                    {
                        customPropertyManager.Get6("Number", true, out string number, out _, out _, out _);

                        if (!string.IsNullOrEmpty(number))
                        {
                            this.number = number;
                        }
                    }
                }
            }
        }

        public string OriginalName { get; private set; }

        public string NewName { get => $"UBW-{number}"; }

        public string SelectionId { get; private set; }

        public swRenameDocumentError_e Result { get; set; }

        public bool IsValid { get => !string.IsNullOrEmpty(SelectionId) && !string.IsNullOrEmpty(OriginalName) && !string.IsNullOrEmpty(NewName) && OriginalName != NewName; }

        public bool IsMatch (ComponentInfo componentInfo)
        {
            return componentInfo.OriginalName == OriginalName || componentInfo.NewName == OriginalName || componentInfo.NewName == NewName || componentInfo.NewName == OriginalName;
        }
    }
}
