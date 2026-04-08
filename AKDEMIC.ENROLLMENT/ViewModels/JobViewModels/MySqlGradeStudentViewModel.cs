using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.ViewModels.JobViewModels
{
    public class MySqlGradeStudentViewModel
    {
        public string UserName { get; set; }
        public string CurriculumCode { get; set; }
        public string CourseCode { get; set; }
        public string CareerCode { get; set; }
        public string TermNumber { get; set; }
        public string TermYear { get; set; }
        public int Order { get; set; }
        public string OrderName { get; set; }
        public decimal Grade { get; set; }
    }

    public class MySqlFinalGradeStudentViewModel
    {
        public string UserName { get; set; }
        public string CurriculumCode { get; set; }
        public string CourseCode { get; set; }
        public string CareerCode { get; set; }
        public string TermNumber { get; set; }
        public string TermYear { get; set; }
        public string ModNot { get; set; }
        public decimal Grade { get; set; }
    }
}
