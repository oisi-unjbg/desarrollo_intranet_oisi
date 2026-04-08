using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.ViewModels.PdfViewModels
{
    public class EducationalRateSummaryViewModel
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public IList<string> Accountings { get; set; }
        public IList<string> PrefixAccountings { get; set; }
        public IList<decimal> TotalAccountings { get; set; }
        public IList<DailyEducationalRateSummaryViewModel> Rows { get; set; }
    }

    public class DailyEducationalRateSummaryViewModel
    {
        public int Day { get; set; }
        public decimal Total { get; set; } = 0.00M;
        public decimal SIAF { get; set; } = 0.00M;
        public decimal Entry { get; set; } = 0.00M;
        public IList<decimal> Summaries { get; set; }
    }
}
