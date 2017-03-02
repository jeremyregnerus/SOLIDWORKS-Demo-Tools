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

namespace UpdateDocumentsAddIn
{
    [ComVisible(true)]
    [ProgId(TASKPANEHOSTNAME)]
    public partial class TaskPaneHost : UserControl
    {
        public const string TASKPANEHOSTNAME = "UpdateDocumentsAddIn.TaskPaneHost";

        public TaskPaneHost()
        {
            InitializeComponent();
        }

        public TaskPaneHost(UpdateDocumentsTaskPaneView view)
        {
            View = view;
        }

        public UpdateDocumentsTaskPaneView View
        {
            get { return (UpdateDocumentsTaskPaneView)elementHost.Child; }
            set { elementHost.Child = value; }
        }

    }
}
