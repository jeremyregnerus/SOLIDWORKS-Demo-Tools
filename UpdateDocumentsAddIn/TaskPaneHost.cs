// <copyright file="TaskPaneHost.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// A wrapper for the WPF controls to be displayed in the SolidWorks Task Pane.
    /// </summary>
    [ComVisible(true)]
    [ProgId(TASKPANEHOSTNAME)]
    public partial class TaskPaneHost : UserControl
    {
        /// <summary>
        /// Name of the Task Pane as referenced by the SolidWorks Addin.
        /// </summary>
        public const string TASKPANEHOSTNAME = "UpdateDocumentsAddIn.TaskPaneHost";

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskPaneHost"/> class.
        /// </summary>
        public TaskPaneHost()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="TaskPaneHost"/> class.
        /// </summary>
        /// <param name="view">Task Pane page in WPF format.</param>
        public TaskPaneHost(UpdateDocumentsView view) : base()
        {
            View = view;
        }

        /// <summary>
        /// Gets or sets the Task Pane page.
        /// </summary>
        public UpdateDocumentsView View
        {
            get { return (UpdateDocumentsView)elementHost.Child; }
            set { elementHost.Child = value; }
        }
    }
}
