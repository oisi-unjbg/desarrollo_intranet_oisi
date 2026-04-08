using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseRecognitionViewModels
{
    public class StudentViewModel: AddCourseRecognition
    {
        public Guid Id { get; set; }

        public string Term { get; set; }

        public int AcademicYear { get; set; }

        public decimal MinGrade { get; set; }

        public string Code { get; set; }

        public string FullName { get; set; }

        public string Career { get; set; }

        public string CurriculumCode { get; set; }

        public string Faculty { get; set; }

        public bool HasHistory { get; set; }
    }
}
