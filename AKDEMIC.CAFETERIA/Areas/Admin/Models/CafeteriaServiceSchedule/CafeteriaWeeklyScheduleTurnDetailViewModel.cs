using System;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Models.CafeteriaServiceSchedule
{
    public class CafeteriaWeeklyScheduleTurnDetailViewModel
    {
        public Guid Id { get; set; }
        public byte Type { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string Date { get; set; }
        public Guid CafeteriaWeeklyScheduleId { get; set; }

    }
}
