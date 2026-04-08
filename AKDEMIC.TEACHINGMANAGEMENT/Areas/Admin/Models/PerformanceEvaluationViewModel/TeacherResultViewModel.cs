using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Templates.PerformanceEvaluationUser;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.PerformanceEvaluationViewModel
{
    public class TeacherResultViewModel
    {
        public string HeaderText { get; set; }
        public string Image { get; set; }
        public string Evaluation { get; set; }
        public string FromRole { get; set; }
        public string Term { get; set; }
        public string Teacher { get; set; }
        public string GraphSVG { get; set; }
        public string AcademicDepartment { get; set; }
        public string Section { get; set; }
        public string Course { get; set; }
        public List<TeacherResultRaitingScaleViewModel> RaitingScales { get; set; }
        public PerformanceEvaluationUserDetail UserDetail { get; set; }
    }

    public class TeacherResultRaitingScaleViewModel
    {
        public string Description { get; set; }
        public byte Value { get; set; }
    }
}
