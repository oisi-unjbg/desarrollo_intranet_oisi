using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.AdmittedPostulantViewModels
{
    public class PdfReportViewModel
    {
        public string Faculty { get; set; }
        public string Logo { get; set; }

        public string Career { get; set; }

        public string Term { get; set; }

        public List<StudentReportViewModel> Students { get; set; }
    }
}
