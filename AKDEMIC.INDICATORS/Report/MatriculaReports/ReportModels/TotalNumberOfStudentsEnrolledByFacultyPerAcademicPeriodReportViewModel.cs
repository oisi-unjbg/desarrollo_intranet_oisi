using Microsoft.AspNetCore.Mvc.Rendering;

namespace AKDEMIC.INDICATORS.Report.MatriculaReports.ReportModels
{
    public class TotalNumberOfStudentsEnrolledByFacultyPerAcademicPeriodReportViewModel
    {
        public SelectList Terms { get; set; }
    }
    public class TotalNumberOfEntrantsOfTheAdmissionExamByFacultyViewModel
    {
        public SelectList Faculties { get; set; }
    }
}
