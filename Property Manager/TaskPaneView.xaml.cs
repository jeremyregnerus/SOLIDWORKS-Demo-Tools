// <copyright file="TaskPaneView.xaml.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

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
