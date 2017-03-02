using System;
using System.Globalization;
using System.Windows.Data;

namespace SOLIDWORKS_Property_Manager_Addin.Converters
{
    public class BooleanToBooleanInverseConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return !(bool)value;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return !(bool)value;
        }
    }
}
