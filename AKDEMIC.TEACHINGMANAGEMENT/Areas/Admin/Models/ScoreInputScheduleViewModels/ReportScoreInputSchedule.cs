using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.ScoreInputScheduleViewModels
{
    public class ReportScoreInputSchedule
    {
        public Guid Id { get; set; }
        public string Term { get; set; }
        public bool ByUnits { get; set; }
        public Guid TermId { get; set; }
        public List<ReportDetail> Details { get; set; }
    }

    public class ReportDetail
    {
        public int Unit { get; set; }
        public string DateTime { get; set; }
    }
}
