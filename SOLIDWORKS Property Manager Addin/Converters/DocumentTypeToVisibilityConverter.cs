using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Data;

namespace SOLIDWORKS_Property_Manager_Addin.Converters
{
    class DocumentTypeToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string parameterString = (string)parameter;

            if (string.IsNullOrEmpty(parameterString)) return Visibility.Visible;
            
            string[] typesAsString = ((string)parameter).Split("|".ToCharArray());
            
            if (typesAsString.Contains(((int)value).ToString()))
            {
                return Visibility.Visible;
            }
            else
            {
                return Visibility.Collapsed;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException("DocumentTypeToVisibilityConverter only supports One-Way data-binding");
        }
    }
}
