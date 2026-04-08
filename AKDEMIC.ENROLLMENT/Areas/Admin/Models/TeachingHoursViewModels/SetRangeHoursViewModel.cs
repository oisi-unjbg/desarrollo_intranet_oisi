using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.TeachingHoursViewModels
{
    public class SetRangeHoursViewModel
    {
        public Guid? Id { get; set; }

        public TimeSpan StartTime { get; set; }

        public TimeSpan EndTime { get; set; }
    }
}
