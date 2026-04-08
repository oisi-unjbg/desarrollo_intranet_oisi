using System;
using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.ViewModels.PdfViewModels
{
    public class EnrollmentReportViewModel
    {
        public Guid CurriculumId { get; set; }
        public string StudentCode { get; set; }
        public string StudentName { get; set; }
        public string SchoolName { get; set; }
        public string Semester { get; set; }
        public string PrintingDate { get; set; }

        public List<CourseTermViewModel> RegisterCourseTerms { get; set; }
        public List<CoursesScheduleViewModel> Schedule { get; set; }

    }

    public class CourseTermViewModel
    {
        public Guid StudentSectionId { get; set; }
        public string Cicle { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public string Section { get; set; }
        public string Credits { get; set; }
        public string Times { get; set; }
        public Guid CourseId { get; set; }
        public SectionDetailViewModel SectionDetailViewModel { get; set; }
    }

    public class CoursesScheduleViewModel
    {
        public string WeekDay { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string CourseName { get; set; }
        public string Classroom { get; set; }
    }
    public class SectionDetailViewModel
    {
        public string Section { get; set; }
        public string Times { get; set; }
        public string EndTime { get; set; }
    }

}
