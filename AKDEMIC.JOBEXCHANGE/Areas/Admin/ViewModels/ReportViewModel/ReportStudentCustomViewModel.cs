using System;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ReportViewModel
{
    public class ReportStudentCustomViewModel
    {
        public int Year { get; set; }
        public Guid CareerId { get; set; }
        public Guid FacultyId { get; set; }
    }
}
