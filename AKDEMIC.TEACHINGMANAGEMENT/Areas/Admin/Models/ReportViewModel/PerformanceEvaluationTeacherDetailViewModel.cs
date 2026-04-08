using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.ReportViewModel
{
    public class PerformanceEvaluationTeacherDetailViewModel
    {
        public Guid TermId { get; set; }
        public Guid PerformanceEvaluationId { get; set; }
        public string TermName { get; set; }
        public string TeacherFullName { get; set; }
        public string TeacherId { get; set; }
        public string PerformanceEvaluationName { get; set; }
        public string AcademicDepartment { get; set; }
    }
}
