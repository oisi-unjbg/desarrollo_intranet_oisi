using System;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Models.CafeteriaServiceSchedule
{
    public class WeekViewModel
    {
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public Guid CafeteriaServiceId { get; set; }
        public Guid Id { get; set; }
        public string Description { get; set; }
    }
    public class DaysViewModel
    {
        public Guid Id { get; set; }
        public Guid WeekId { get; set; }
        public int Day { get; set; }
        public Guid Menu { get; set; }
        public int Type { get; set; }
        public string EndTime { get; set; }
        public string StartTime { get; set; }
    }
}
