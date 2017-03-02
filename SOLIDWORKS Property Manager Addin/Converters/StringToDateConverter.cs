using System;
using System.Globalization;
using System.Windows.Data;

namespace SOLIDWORKS_Property_Manager_Addin.Converters
{
    public class StringToDateConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string dateString = (string)value;
            if (string.IsNullOrEmpty(dateString)) return null;

            DateTime date = new DateTime();

            DateTime.TryParse(dateString, out date);

            return date;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null) return "";
            DateTime date = (DateTime)value;
            return date.Date.ToString("d");
        }
    }
}
