using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Helpers
{
    public class ConvertHelpers : CORE.Helpers.ConvertHelpers
    {
        public static string GetStringDatetimeRange(DateTime start, DateTime end)
        {
            var date = "";

            if (start.Date == end.Date)
                date = $"{start.Date.Day.ToString().PadLeft(2, '0')} de {CORE.Helpers.ConstantHelpers.MONTHS.VALUES[start.Date.Month]} de {start.Date.Year}";
            else if (start.Date.Month == end.Date.Month && start.Date.Year == end.Date.Year)
                date = $"{start.Date.Day.ToString().PadLeft(2, '0')} al {end.Date.Day.ToString().PadLeft(2, '0')} de {CORE.Helpers.ConstantHelpers.MONTHS.VALUES[start.Date.Month]} de {start.Date.Year}";
            else if (start.Date.Year == end.Date.Year)
                date = $"{start.Date.Day.ToString().PadLeft(2, '0')} de {CORE.Helpers.ConstantHelpers.MONTHS.VALUES[start.Date.Month]} al {end.Date.Day.ToString().PadLeft(2, '0')} de {CORE.Helpers.ConstantHelpers.MONTHS.VALUES[end.Date.Month]} de {start.Date.Year}";
            else
                date = $"{start.Date.Day.ToString().PadLeft(2, '0')} de {CORE.Helpers.ConstantHelpers.MONTHS.VALUES[start.Date.Month]} de {start.Date.Year} al {end.Date.Day.ToString().PadLeft(2, '0')} de {ConstantHelpers.MONTHS.VALUES[end.Date.Month]} de {end.Date.Year}";

            return date;
        }
    }
}
