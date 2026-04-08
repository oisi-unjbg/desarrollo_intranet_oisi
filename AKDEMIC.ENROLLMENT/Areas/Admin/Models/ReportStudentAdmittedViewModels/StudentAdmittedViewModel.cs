using System.Collections.Generic;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.CareerViewModels;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.ReportStudentAdmittedViewModels
{
    public class StudentAdmittedViewModel
    {
        public string TermName { get; set; }
        public CareerViewModel Career { get; set; }
        public List<StudentCoursesViewModel> ListStudentCourses { get; set; }
        public string Logo { get; set; }
    }
}
