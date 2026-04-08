using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherCourseViewModel
{
    public class SectionViewModel
    {
        public Guid CourseId { get; set; }
        public Guid SectionId { get; set; }
        public Guid TermId { get; set; }
        public string TeacherId { get; set; }
    }
}
