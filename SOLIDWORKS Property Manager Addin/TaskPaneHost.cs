using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using SolidWorks.Interop.sldworks;
using SolidWorks.Interop.swcommands;
using SolidWorks.Interop.swconst;
using SolidWorks.Interop.swpublished;
using SolidWorksTools;

namespace SOLIDWORKS_Property_Manager_Addin
{
    [ComVisible(true)]
    [ProgId(TASKPANEHOSTNAME)]
    public partial class TaskPaneHost : UserControl
    {
        public const string TASKPANEHOSTNAME = "SOLIDWORKS_Property_Manager_Addin.TaskPaneHost";

        public TaskPaneHost()
        {
            InitializeComponent();
        }

        public TaskPaneHost(PropertyTaskPaneView view) : this()
        {
            View = view;
        }

        public PropertyTaskPaneView View
        {
            get { return (PropertyTaskPaneView)elementHost.Child; }
            set { elementHost.Child = value; }
        }
    }
}
