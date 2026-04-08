using AKDEMIC.CORE.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.EnrollmentDirectedCourseViewModels
{
    public class EnrollmentDirectedCourseDataViewModel
    {
        public List<DirectedCourseDataViewModel> StudentEnrollmentDirectedCourse { get; set; }
        public string Curriculum { get; set; }
    }

    public class DirectedCourseDataViewModel
    {
        public string CourseName { get; set; }
        public string CourseCode { get; set; }
        public byte AcademicYear { get; set; }
        public int StudentDirectedCount { get; set; }
        public string strAcademicYear => "NIVEL: -SEMESTRE: " + (AcademicYear > 0 ? ConstantHelpers.ACADEMIC_YEAR.TEXT[AcademicYear] : "");
    }

    public class EnrollmentDirectedCourseDataReportViewModel
    {
        public List<EnrollmentDirectedCourseDataViewModel> Details { get; set; }
        public string Term { get; set; }
        public string Faculty { get; set; }
        public string Career { get; set; }
        public string Logo { get; set; }
        public string SuperiorText { get; set; }
        public string HeaderText { get; set; }
        public string SubheaderText { get; set; }
    }
}
