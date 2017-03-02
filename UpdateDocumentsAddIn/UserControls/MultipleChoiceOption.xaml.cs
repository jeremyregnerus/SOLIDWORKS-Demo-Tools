using SolidWorksUpdater;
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

namespace UpdateDocumentsAddIn.UserControls
{
    /// <summary>
    /// Interaction logic for MultipleChoiceOption.xaml
    /// </summary>
    public partial class MultipleChoiceOption : UserControl
    {
        public MultipleChoiceOption()
        {
            InitializeComponent();
        }

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register(nameof(Value), typeof(MultipleChoiceOptionEnum), typeof(MultipleChoiceOption));

        public MultipleChoiceOptionEnum Value
        {
            get { return (MultipleChoiceOptionEnum)GetValue(ValueProperty); }
            set { SetValue(ValueProperty, value); }
        }

        public string Option1
        {
            get { return option1.Content.ToString(); }
            set { option1.Content = value; }
        }

        public string Option2
        {
            get { return option2.Content.ToString(); }
            set { option2.Content = value; }
        }

        public string Option3
        {
            get { return option3.Content.ToString(); }
            set { option3.Content = value; }
        }
    }
}
