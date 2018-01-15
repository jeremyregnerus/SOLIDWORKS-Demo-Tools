using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Forms;

namespace PrepareDocuments.Converters
{
    public class BooleanToCheckedConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (bool)value ? CheckState.Checked : CheckState.Unchecked;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (CheckState)value == CheckState.Checked;
        }
    }
}
