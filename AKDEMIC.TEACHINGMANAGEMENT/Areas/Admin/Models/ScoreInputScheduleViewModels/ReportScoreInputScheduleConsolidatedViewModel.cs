using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.ScoreInputScheduleViewModels
{
    public class ReportScoreInputScheduleConsolidatedViewModel
    {
        public string HeaderText { get; set; }
        public string Img { get; set; }
        public string Career { get; set; }
        public string Term { get; set; }
        public List<ReportScoreInputScheduleConsolidatedDetailsViewModel> Details { get; set; }
    }

    public class ReportScoreInputScheduleConsolidatedDetailsViewModel
    {
        public string Teachers { get; set; }
        public string Section { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public bool HasEvaluations { get; set; }
        public int CourseUnitsQuantity { get; set; }
        public bool Complete { get; set; }
        public int Evaluations { get; set; }
    }
}
