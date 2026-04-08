using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.GroupViewModel
{
    public class PdfReportViewModel
    {
        public string HeaderText { get; set; }
        public string Image { get; set; }
        public string Career { get; set; }
        public string Term { get; set; }
        public string Curriculum { get; set; }
        public List<SectionCodeViewModel> SectionCodes { get; set; }
        public List<AcademicYearCourseViewModel> AcademicYearCourses { get; set; }
    }

    public class SectionCodeViewModel
    {
        public string Code { get; set; }
    }
    
    public class AcademicYearCourseViewModel
    {
        public int AcademicYear { get; set; }
        public List<CourseViewModel> Courses { get; set; }
    }

    public class CourseViewModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public List<SectionViewModel> Sections{ get; set; }
    }

    public class SectionViewModel
    {
        public string Code { get; set; }
        public int Vacancies { get; set; }
        public int Enrolled { get; set; }
    }
}
