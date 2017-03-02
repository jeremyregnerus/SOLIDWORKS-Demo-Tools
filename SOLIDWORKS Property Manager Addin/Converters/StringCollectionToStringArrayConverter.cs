using System;
using System.Collections.Specialized;
using System.Globalization;
using System.Windows.Data;

namespace SOLIDWORKS_Property_Manager_Addin.Converters
{
    public class StringCollectionToStringArrayConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            StringCollection list = (StringCollection)value;
            string[] newList = new string[list.Count];
            list.CopyTo(newList, 0);
            return newList;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            StringCollection newList = new StringCollection();
            newList.AddRange((string[])value);
            return newList;
        }
    }
}
