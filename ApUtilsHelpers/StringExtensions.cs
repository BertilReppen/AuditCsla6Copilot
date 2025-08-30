using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApUtilsHelpers
{
    public static class StringExtensions
    {
        public static string ToStandardDateTimeFormat(this string incomingDateTimeString)
        {
            if (string.IsNullOrEmpty(incomingDateTimeString))
            {
                return string.Empty;
            }
            string result = string.Empty;

            DateTime date;
            bool validFormat = DateTime.TryParseExact(incomingDateTimeString, standardDateTimeFormat, 
                                               CultureInfo.InvariantCulture, DateTimeStyles.None, out date);

            if (validFormat)
            {
                return incomingDateTimeString;
            }

            DateTime dateOriginal = DateTime.Parse(incomingDateTimeString);

            result = dateOriginal.ToString(standardDateTimeFormat);


            return result;
        }


        #region Fields & Properties
        private static string standardDateTimeFormat = "yyyy-MM-ddTHH:mm:ss";
        #endregion
    }
}
