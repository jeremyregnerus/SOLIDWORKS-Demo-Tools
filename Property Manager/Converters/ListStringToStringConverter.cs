// <copyright file="ListStringToStringConverter.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Windows.Data;

namespace PropertyManager.Converters
{
    /// <summary>
    /// <see cref="IValueConverter"/> that converts a <see cref="StringCollection"/> to a <see cref="string"/>.
    /// </summary>
    public class ListStringToStringConverter : IValueConverter
    {
        /// <inheritdoc/>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is List<string> list)
            {
                list.Sort();
                return string.Join(Environment.NewLine, list);
            }
            else
            {
                return string.Empty;
            }
        }

        /// <inheritdoc/>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string s)
            {
                return new List<string>(s.Split(new string[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries));
            }
            else
            {
                return new List<string>();
            }
        }
    }
}
