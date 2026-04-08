using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.ViewModels.JobViewModels
{
    public class CourseEquivalenceViewModels
    {
        public AcademicYearCourseViewModel Course { get; set; }
        public AcademicYearCourseViewModel CourseEquivalent { get; set; }
    }

    public class AcademicYearCourseViewModel
    {
        public Guid CourseId { get; set; }
        public string CourseCode { get; set; }
        public int AcademicYearCourse { get; set; }
        public string AcademicProgram { get; set; }
        public string CourseName { get; set; }
        public string CourseCareerCode { get; set; }
    }
}
