using AKDEMIC.LAURASSIA.Helpers;
using System;

namespace AKDEMIC.LAURASSIA.Extensions
{
    public static class DateTimeExtensions
    {
        public static DateTime ToLocalDate(this DateTime val)
        {
            return TimeZoneInfo.ConvertTime(val, TimeZoneInfo.FindSystemTimeZoneById(ConstantHelpers.TIMEZONE_NAME));
        }
    }
}
