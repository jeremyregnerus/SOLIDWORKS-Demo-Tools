// <copyright file="UpdateDocumentsView.xaml.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using System.Windows.Controls;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Interaction logic for UpdateDocumentsTaskPaneView.xaml.
    /// </summary>
    public partial class UpdateDocumentsView : UserControl
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateDocumentsView"/> class.
        /// </summary>
        public UpdateDocumentsView()
        {
            InitializeComponent();
        }

        private void TextBox_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            Regex r = new Regex("[^0-9]+");
            e.Handled = r.IsMatch(e.Text);
        }
    }
}
