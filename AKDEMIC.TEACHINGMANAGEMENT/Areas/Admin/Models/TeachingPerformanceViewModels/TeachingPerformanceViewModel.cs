using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeachingPerformanceViewModels
{
    public class TeachingPerformanceViewModel
    {
        public string Teacher { get; set; }
        public string UserName { get; set; }
        public string AcademicDepartment { get; set; }
        public TeachingPerformanceTermViewModel Term { get; set; }
        public TeachingPerformanceTermViewModel PrevTerm { get; set; }
    }

    public class TeachingPerformanceTermViewModel
    {
        public string Term { get; set; }
        public List<TeachingPerformanceEvaluationViewModel> Evaluations { get; set; }
    }

    public class TeachingPerformanceEvaluationViewModel
    {
        public string EvaluationCode { get; set; }
        public decimal Qualification { get; set; }
    }
}
