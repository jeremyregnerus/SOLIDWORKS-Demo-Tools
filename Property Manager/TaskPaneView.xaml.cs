// <copyright file="TaskPaneView.xaml.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System.Windows.Controls;

namespace PropertyManager
{
    /// <summary>
    /// Interaction logic for TaskPaneView.xaml.
    /// </summary>
    public partial class TaskPaneView : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="TaskPaneView"/> class.
        /// </summary>
        /// <param name="viewModel">ViewModel to control the View.</param>
        public TaskPaneView(ITaskPaneViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
