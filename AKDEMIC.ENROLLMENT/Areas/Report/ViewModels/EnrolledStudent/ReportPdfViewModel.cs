using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.EnrolledStudent
{
    public class ReportPdfViewModel
    {
        public string Faculty { get; set; }
        public string AcademicProgram { get; set; }
        public string Term { get; set; }
        public string AcademicYear { get; set; }

        public string Logo { get; set; }
        public string SuperiorText { get; set; }
        public string HeaderText { get; set; }
        public string SubheaderText { get; set; }

        public List<ReportPdFDetailViewModel> Students { get; set; }
    }

    public class ReportPdFDetailViewModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Modality { get; set; }
        public string Document { get; set; }
        public string Career { get; set; }
    }
}
