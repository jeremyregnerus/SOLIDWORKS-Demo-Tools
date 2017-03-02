using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Windows.Data;

namespace SOLIDWORKS_Property_Manager_Addin.Converters
{
    public class StringCollectionToStringConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            StringCollection inputList;

            if (value != null && value is StringCollection)
            {
                inputList = (StringCollection)value;
            }
            else
            {
                inputList = new StringCollection();
            }

            List<string> newlist = new List<string>();

            foreach (string item in inputList)
            {
                newlist.Add(item);
            }

            newlist.Sort();

            string output = string.Empty;

            for (int i = 0; i < newlist.Count; i++)
            {
                output += newlist[i];
                if (i < newlist.Count - 1)
                {
                    output += Environment.NewLine;
                }
            }

            return output;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            string input = (string)value;

            List<string> newList = new List<string>();
            newList.AddRange(input.Split(new string[] { Environment.NewLine }, StringSplitOptions.None));
            newList.Sort();

            StringCollection output = new StringCollection();
            output.AddRange(newList.ToArray());

            return output;
        }
    }
}
