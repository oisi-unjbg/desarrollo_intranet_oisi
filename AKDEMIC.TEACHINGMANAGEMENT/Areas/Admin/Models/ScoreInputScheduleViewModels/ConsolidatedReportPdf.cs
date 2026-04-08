using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.ScoreInputScheduleViewModels
{
    public class ConsolidatedReportPdf
    {
        public string Unit { get; set; }
        public string Career { get; set; }
        public string Curriculum { get; set; }
        public List<SectionViewModel> Sections { get; set; }
    }

    public class SectionViewModel
    {
        public string Career { get; set; }
        public string AcademicYear { get; set; }
        public string Course { get; set; }
        public string Code { get; set; }
        public string PrincipalTeacher { get; set; }
        public List<CourseUnitReportViewModel> CourseUnits { get; set; }
        public string Status { get; set; }
    }

    public class CourseUnitReportViewModel
    {
        public string Unit { get; set; }
        public string Status { get; set; }
    }
}
