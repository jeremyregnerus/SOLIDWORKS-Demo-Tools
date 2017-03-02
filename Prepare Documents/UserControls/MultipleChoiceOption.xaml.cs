using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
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

namespace Prepare_Documents
{
    /// <summary>
    /// Interaction logic for DisplayChoices.xaml
    /// </summary>
    public partial class MultipleChoiceOption : UserControl
    {
        public MultipleChoiceOption()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(nameof(Value),typeof(OptionChoiceEnum),typeof(MultipleChoiceOption));

        public OptionChoiceEnum Value
        {
            get { return (OptionChoiceEnum)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        public string Choice1Text
        {
            get { return Choice1.Content.ToString(); }
            set { Choice1.Content = value; }
        }

        public string Choice2Text
        {
            get { return Choice2.Content.ToString(); }
            set { Choice2.Content = value; }
        }

        public string Choice3Text
        {
            get { return Choice3.Content.ToString(); }
            set { Choice3.Content = value; }
        }

    }
}
