using System;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.ReportViewModels
{
    public class EmployeerReportViewModel
    {
        public Guid Id { get; set; }
        public String Status { get; set; }
        public String CreatedAt { get; set; }
        public string Company { get; set; }
        public string Image { get; set; }
        public String Sector { get; set; }
        public string Position { get; set; }
    }
}
