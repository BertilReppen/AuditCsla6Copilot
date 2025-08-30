using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApUtilsHelpers
{
    public static class DateTimeExtensions
    {
        public static DateTime StartOftheDay(this DateTime incomingDate)
        {
            var result = new DateTime(incomingDate.Year, incomingDate.Month, incomingDate.Day, 0, 0, 0);

            return result;
        }

        public static DateTime EndOftheDay(this DateTime incomingDate)
        {
            var result = new DateTime(incomingDate.Year, incomingDate.Month, incomingDate.Day, 23, 59, 59);

            return result;
        }

        public static DateTime AddBusinessDays(this DateTime date, int days)
        {
            var output = date.AddDays((days / 5) * 7);

            int remainder = days % 5;

            switch (output.DayOfWeek)
            {
                case DayOfWeek.Saturday:
                    if (remainder > 0) date = date.AddDays(-1);
                    break;
                case DayOfWeek.Sunday:
                    if (remainder > 0) date = date.AddDays(-2);
                    break;
                default:
                    if ((int)date.DayOfWeek + remainder > 5) date = date.AddDays(2);
                    break;
            }

            return output.AddDays(remainder);
        }

        public static DateTime GetNextWeekday(this DateTime start, DayOfWeek day)
        {
            int daysToAdd = ((int)day - (int)start.DayOfWeek + 7) % 7;

            return start.AddDays(-daysToAdd);
        }

        public static DateTime GetPreviousWeekday(this DateTime start, DayOfWeek day)
        {
            int daysToSubtract = ((int)start.DayOfWeek - (int)day + 7) % 7;

            return start.AddDays(-daysToSubtract);
        }
    }
}
