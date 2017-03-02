using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NumberGenerator
{
    public static class SerialNumberGenerator
    {
        const int secondsInAMinute = 60;
        const int secondsInAnHour = 3600;
        const int secondsInADay = 86400;
        const int secondsInAYear = 31622400;

        #region Get Long Number

        /// <summary>
        /// Generate a number using the current second of the current day
        /// </summary>
        /// <returns>12 digit Integer representing the second of the current day of the current year</returns>
        public static long GetLongAsSecondOfDay()
        {
            return GetLongAsSecondOfDay(DateTime.UtcNow);
        }

        /// <summary>
        /// Generate a number using the seconds of the specified date
        /// </summary>
        /// <param name="date">DateTime to generate a serial number</param>
        /// <returns>12 digit Integer representing the second and day of the provided DateTime</returns>
        public static long GetLongAsSecondOfDay(DateTime date)
        {
            return GetYearForSerialNumber(date) + GetDayForSerialNumber(date) + GetSecondOfDay(date);
        }

        /// <summary>
        /// Generate a number using the current second of the current year
        /// </summary>
        /// <returns>12 digit Integer representing the second of the current year</returns>
        public static long GetLongAsSecondOfYear()
        {
            return GetLongAsSecondOfYear(DateTime.UtcNow);
        }

        /// <summary>
        /// Generate a number using the seconds of the specified date
        /// </summary>
        /// <param name="date">DateTime to generate a serial number</param>
        /// <returns>12 digit Integer representing the second of the provided DateTime</returns>
        public static long GetLongAsSecondOfYear(DateTime date)
        {
            return GetYearForSerialNumber(date) + GetPreviousDaysAsSeconds(date) + GetSecondOfDay(date);
        }

        #endregion

        #region Get Serial Number

        /// <summary>
        /// Generate a new serial number based on the second of the current day
        /// </summary>
        /// <returns>12 - 13 digit serial number</returns>
        public static string GetSerialNumberFromSecondOfDay()
        {
            return GetSerialNumberFromSecondOfDay(DateTime.UtcNow);
        }

        /// <summary>
        /// Generate a serial number based on the second of the provided day
        /// </summary>
        /// <param name="date">DateTime to generate a serial number</param>
        /// <returns>12 - 13 digit serial number</returns>
        public static string GetSerialNumberFromSecondOfDay(DateTime date)
        {
            return FormatSerialNumber(GetLongAsSecondOfDay(date).ToString());
        }

        /// <summary>
        /// Generate a serial number based on the current second of the year
        /// </summary>
        /// <returns>12 - 13 digit serial number</returns>
        public static string GetSerialNumberFromSecondOfYear()
        {
            return GetSerialNumberFromSecondOfYear(DateTime.UtcNow);
        }

        /// <summary>
        /// Generate a serial number based on the current second of the year provided
        /// </summary>
        /// <param name="date">DateTime to generate a serial number</param>
        /// <returns>12 - 13 digit serial number</returns>
        public static string GetSerialNumberFromSecondOfYear(DateTime date)
        {
            return FormatSerialNumber(GetLongAsSecondOfYear(date).ToString());
        }

        /// <summary>
        /// Formats a serial number to include a dash
        /// </summary>
        /// <param name="serialNumber">Serial Number to format</param>
        /// <returns>Formatted Serial Number</returns>
        private static string FormatSerialNumber(string serialNumber)
        {
            if (serialNumber.Contains("-")) return serialNumber;

            return serialNumber.Insert(serialNumber.Length - 5, "-");
        }

        /// <summary>
        /// Creates a formatted serial number based on a long
        /// </summary>
        /// <param name="serialNumber">Long numeric serial number</param>
        /// <returns>Formatted 12 - 13 digit serial number</returns>
        private static string FormatSerialNumber(long serialNumber)
        {
            string retVal = serialNumber.ToString();
            return retVal.Insert(retVal.Length - 5, "-");
        }

        #endregion

        #region Increment Numbers

        public static string IncrementSerialNumber(string serialNumber)
        {
            if (!serialNumber.Contains("-")) throw new ArgumentOutOfRangeException("Serial Number is not a valid value");

            serialNumber = serialNumber.Remove(serialNumber.IndexOf("-"), 1);
            //serialNumber = serialNumber.Replace("-", "");
            long number = long.Parse(serialNumber);
            number++;

            return FormatSerialNumber(number);
        }

        public static string IncrementSerialNumber(DateTime date)
        {
            date.AddSeconds(1);
            return GetSerialNumberFromSecondOfYear(date);
        }

        #endregion

        #region Internal Number Generators

        /// <summary>
        /// Get the current day of the current year with the correct numerical position for a serial number
        /// </summary>
        /// <returns>7 or 8 digit number representing the current day</returns>
        private static long GetDayForSerialNumber()
        {
            return GetDayForSerialNumber(DateTime.UtcNow);
        }

        /// <summary>
        /// Get the day of the year with the correct numberical position for a serial number
        /// </summary>
        /// <param name="date">DateTime to get the day value from</param>
        /// <returns>7 or 8 digit number representing the provided day of year</returns>
        private static long GetDayForSerialNumber(DateTime date)
        {
            return date.DayOfYear * 100000;
        }

        /// <summary>
        /// Get the days prior to today in seconds
        /// </summary>
        /// <returns>Seconds of the days previous to today</returns>
        private static long GetPreviousDaysAsSeconds()
        {
            return GetPreviousDaysAsSeconds(DateTime.UtcNow);
        }

        /// <summary>
        /// Get the days prior to the specified day in seconds
        /// </summary>
        /// <param name="date">DateTime to get the previous days in seconds</param>
        /// <returns>Seconds of the days previous to the provided DateTime</returns>
        private static long GetPreviousDaysAsSeconds(DateTime date)
        {
            return (date.DayOfYear - 1) * secondsInADay;
        }

        /// <summary>
        /// Get the second of the current day
        /// </summary>
        /// <returns>Second of the current day</returns>
        private static long GetSecondOfDay()
        {
            return GetSecondOfDay(DateTime.UtcNow);
        }

        /// <summary>
        /// Get the seconds of the provided day
        /// </summary>
        /// <param name="date">Date to get the seconds of the day from</param>
        /// <returns>Second of day of the provided DateTime</returns>
        private static long GetSecondOfDay(DateTime date)
        {
            return (date.Hour * secondsInAnHour) + (date.Minute * secondsInAMinute) + date.Second;
        }

        /// <summary>
        /// Get the Current Year as the last 2 to 3 digits
        /// </summary>
        /// <returns>Integer representing the current year minus millenium</returns>
        private static long GetYear()
        {
            return GetYear(DateTime.UtcNow);
        }

        /// <summary>
        /// Get the Year from a Date as the last 2 or 3 digits
        /// </summary>
        /// <param name="date">DateTime to get the Year from</param>
        /// <returns>Integer representing the provided date minus millenium</returns>
        private static long GetYear(DateTime date)
        {
            return date.Year % 1000;
        }

        /// <summary>
        /// Get the current year with correct numerical position for a serial number
        /// </summary>
        /// <returns>12 digit representation of provided year depending on century (13 in next century)</returns>
        private static long GetYearForSerialNumber()
        {
            return GetYearForSerialNumber(DateTime.UtcNow);
        }

        /// <summary>
        /// Get a year with the correct numerical position for a serial number
        /// </summary>
        /// <param name="date">DateTime to get the year value from</param>
        /// <returns>12 or 13 digit representation of provided year depending on century</returns>
        private static long GetYearForSerialNumber(DateTime date)
        {
            //long year = date.Year % 1000;
            //return year * 100000000;
            return GetYear(date) * 100000000;
        }

        #endregion

    }
}
