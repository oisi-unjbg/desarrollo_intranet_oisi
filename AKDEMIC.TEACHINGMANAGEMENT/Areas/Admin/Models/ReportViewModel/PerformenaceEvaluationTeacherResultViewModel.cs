using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Templates.PerformanceEvaluationUser;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.ReportViewModel
{
    public class PerformenaceEvaluationTeacherResultViewModel
    {
        public string Image { get; set; }
        public string Term { get; set; }
        public string Evaluation { get; set; }
        public string Section { get; set; }
        public string Course { get; set; }
        public string AcademicDepartment { get; set; }
        public string Teacher { get; set; }
        public int EvaluatedStudents { get; set; }
        public PerformanceEvaluationUserDetail UserDetail { get; set; }
    }
}
