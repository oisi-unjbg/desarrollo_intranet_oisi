using System.Globalization;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.ReportUserAtendedViewModels
{
    public class Entry
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public string MonthName
        {
            get
            {
                return CultureInfo.CurrentCulture.DateTimeFormat.GetMonthName(this.Month);
            }
        }
        public int Total { get; set; }
    }

    public class Month
    {
        public int MonthNumber { get; set; }
        public string Description { get; set; }

    }

    public class StudentAttended
    {
        public string UserName { get; set; }
        public string Fullname { get; set; }
        public string Email { get; set; }
        public string Faculty { get; set; }
        public string MonthDescription { get; set; }
    }
}
