using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseEquivalence
{
    public class CourseEquivalenceViewModel
    {
        public Guid CurriculumId { get; set; }

        public Guid AcademicYearCourseId { get; set; }

        public Guid OldAcademicYearCourseId { get; set; }

        public bool ReplaceGrade { get; set; }
        
        public bool IsOptional { get; set; }
    }
}
