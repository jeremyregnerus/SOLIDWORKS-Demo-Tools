// <copyright file="StringToIntegerConverter.cs" company="Dassault Systemes, SOLIDWORKS">
// Copyright (c) Dassault Systemes, SOLIDWORKS. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;

namespace UpdateDocumentsAddIn.Converters
{
    /// <summary>
    /// <see cref="IValueConverter"/> for converting a <see cref="string"/> to an <see cref="int"/>.
    /// </summary>
    [System.Diagnostics.CodeAnalysis.SuppressMessage("StyleCop.CSharp.DocumentationRules", "SA1625:Element documentation should not be copied and pasted", Justification = "Not Applicable")]
    [System.Diagnostics.CodeAnalysis.SuppressMessage("Design", "CA1062:Validate arguments of public methods", Justification = "Converting number to string.")]
    public class StringToIntegerConverter : IValueConverter
    {
        /// <summary>
        /// Converts a <see cref="string"/> value to an <see cref="int"/> value.
        /// </summary>
        /// <param name="value">A string value that should be provided as an integer.</param>
        /// <param name="targetType"><inheritdoc/></param>
        /// <param name="parameter"><inheritdoc/></param>
        /// <param name="culture"><inheritdoc/></param>
        /// <returns>A <see cref="int"/> value of the string provided.</returns>
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return int.Parse((string)value);
        }

        /// <summary>
        /// Converts a <see cref="int"/> value to a <see cref="string"/>.
        /// </summary>
        /// <param name="value">An <see cref="int"/> to get the string representation from.</param>
        /// <param name="targetType"><inheritdoc/></param>
        /// <param name="parameter"><inheritdoc/></param>
        /// <param name="culture"><inheritdoc/></param>
        /// <returns>A <see cref="string"/> value representing an integer.</returns>
        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value.ToString();
        }
    }
}
