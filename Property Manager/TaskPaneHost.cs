// <copyright file="TaskPaneHost.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace PropertyManager
{
    /// <summary>
    /// This element contains the WPF Control used by the addin.
    /// </summary>
    [ComVisible(true)]
    [ProgId(TASKPANEHOSTNAME)]
    public partial class TaskPaneHost : UserControl
    {
        /// <summary>
        /// Name of the task pane host to be used by the SolidWorks addin.
        /// </summary>
        public const string TASKPANEHOSTNAME = "PropertyManager.TaskPaneHost";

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
        /// <param name="view">View to display to the user.</param>
        public TaskPaneHost(TaskPaneView view) : this()
        {
            View = view;
        }

        /// <summary>
        /// Gets or sets the WPF control to display to the user.
        /// </summary>
        public TaskPaneView View
        {
            get => (TaskPaneView)elementHost.Child;

            set => elementHost.Child = value;
        }
    }
}
