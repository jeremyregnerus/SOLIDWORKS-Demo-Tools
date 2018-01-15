using System.Windows.Controls;

namespace SOLIDWORKS_Property_Manager_Addin
{
    /// <summary>
    /// Interaction logic for TaskPaneView.xaml
    /// </summary>
    public partial class PropertyTaskPaneView : UserControl
    {
        public PropertyTaskPaneView()
        {
            InitializeComponent();
            DataContext = new PropertyTaskPaneViewModel();
        }
    }
}
