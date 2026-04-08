using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherSectionViewModel
{
    public class CourseScheduleLoadPDfViewModel
    {
        public string HeaderText { get; set; }
        public string Img { get; set; }
        public string Term { get; set; }
        public List<Curriculums> Curriculums { get; set; }
    }

    public class Curriculums
    {
        public string Code { get; set; }
        public List<CourseScheduleLoadViewModel> Courses { get; set; }
    }

    public class CourseScheduleLoadViewModel
    {
        public int AcademicYearNumber { get; set; }
        public string CourseCode { get; set; }
        public string Course { get; set; }
        public string Section { get; set; }
        public int EnrolledStudents { get; set; }
        public string AcademicYear { get; set; }

        public double TheoreticalHours { get; set; }
        public double VirtualHours { get; set; }
        public double PracticalHours { get; set; }
        public double SeminarHours { get; set; }

        public List<CourseScheduleLoadDetailViewModel> Schedules { get; set; }
    }

    public class CourseScheduleLoadDetailViewModel
    {
        public int WeekDay { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public string ScheduleFormat { get; set; }
    }
}
