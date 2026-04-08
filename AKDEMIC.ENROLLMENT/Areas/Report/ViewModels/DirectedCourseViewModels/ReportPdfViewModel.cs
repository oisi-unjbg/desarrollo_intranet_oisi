using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.DirectedCourseViewModels
{
    public class ReportPdfViewModel
    {
        public string Faculty { get; set; }
        public string Career { get; set; }
        public string Term { get; set; }

        public string Logo { get; set; }
        public string SuperiorText { get; set; }
        public string HeaderText { get; set; }
        public string SubheaderText { get; set; }

        public List<ReportPdFDetailViewModel> Students { get; set; }
    }

    public class ReportPdFDetailViewModel
    {
        public string Teacher { get; set; }
        public string Term { get; set; }
        public string Course { get; set; }
        public string Career { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string Document { get; set; }
    }
}
