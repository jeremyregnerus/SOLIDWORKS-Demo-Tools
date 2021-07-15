// <copyright file="MultipleChoiceOption.xaml.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System.Windows;
using System.Windows.Controls;
using UpdateDocuments;

namespace UpdateDocumentsAddIn
{
    /// <summary>
    /// Interaction logic for MultipleChoiceOption.xaml.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Naming", "CA1708:Identifiers should differ by more than case", Justification = "Options are 1, 2 and 3.")]
    public partial class MultipleChoiceOption : UserControl
    {
        /// <summary>
        /// Gets a dependency property that WPF uses for binding to this control.
        /// </summary>
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(nameof(Value), typeof(MultipleChoiceOptionEnum), typeof(MultipleChoiceOption));

        /// <summary>
        /// Initializes a new instance of the <see cref="MultipleChoiceOption"/> class.
        /// </summary>
        public MultipleChoiceOption()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Gets or sets the value of this Multiple Choice Option control.
        /// </summary>
        public MultipleChoiceOptionEnum Value
        {
            get => (MultipleChoiceOptionEnum)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        /// <summary>
        /// Gets or sets the descriptive text for the first choice.
        /// </summary>
        public string Option1
        {
            get => option1.Content.ToString();
            set => option1.Content = value;
        }

        /// <summary>
        /// Gets or sets the descriptive text for the second choice.
        /// </summary>
        public string Option2
        {
            get => option2.Content.ToString();
            set => option2.Content = value;
        }

        /// <summary>
        /// Gets or sets the descriptive text for the third choice.
        /// </summary>
        public string Option3
        {
            get => option3.Content.ToString();
            set => option3.Content = value;
        }
    }
}
