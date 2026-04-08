using Microsoft.AspNetCore.Mvc.Rendering;

namespace AKDEMIC.INDICATORS.Report.IntranetReports.ReportModels
{
    public sealed class QuantityOfAllPassingStudentsViewModel
    {
        public SelectList TermsSelectList { get; set; }
        public SelectList FacultioesSelectList { get; set; }
    }
}