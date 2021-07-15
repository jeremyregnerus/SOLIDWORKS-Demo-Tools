// <copyright file="MultipleChoiceOptionToBooleanConverter.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Globalization;
using System.Windows.Data;
using UpdateDocuments;

namespace UpdateDocumentsAddIn.Converters
{
    /// <summary>
    /// <see cref="IValueConverter"/> for converting a <see cref="MultipleChoiceOption"/> to a <see cref="bool"/>.
    /// </summary>
    public class MultipleChoiceOptionToBooleanConverter : IValueConverter
    {
        /// <inheritdoc/>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is MultipleChoiceOptionEnum v && parameter is MultipleChoiceOptionEnum p)
            {
                return v == p;
            }

            return false;
        }

        /// <inheritdoc/>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is bool b && b ? parameter : Binding.DoNothing;
        }
    }
}
