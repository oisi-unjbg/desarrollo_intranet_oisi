using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.SectionChangeViewModels
{
    public class SectionViewModel
    {
        public Guid CourseTermId { get; set; }
        public string Code { get; set; }
        public int Vacancies { get; set; }
        public bool AdminView { get; set; }
        public string Faculty { get; set; }
        public string Career { get; set; }
        public bool TermFinished { get; set; }
        public string Course { get; set; }
        public string Section { get; set; }
        public string AcademicProgram { get; set; }
        public string Credits { get; set; }
        public int EnrolledStudents { get; set; }
        public int VancaciesAvailable => (Vacancies - EnrolledStudents);
    }
}
