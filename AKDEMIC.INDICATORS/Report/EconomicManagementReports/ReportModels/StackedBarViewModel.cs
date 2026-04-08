using System.Collections.Generic;

namespace AKDEMIC.INDICATORS.Report.EconomicManagementReports.ReportModels
{
    public class StackedBarViewModel
    {
        public string Name { get; set; }
        public List<string> Categories { get; set; }
        public List<decimal> Values { get; set; }
    }
}
