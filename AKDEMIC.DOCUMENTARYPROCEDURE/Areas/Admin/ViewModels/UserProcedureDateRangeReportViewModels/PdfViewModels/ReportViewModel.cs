using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserProcedureDateRangeReportViewModels.PdfViewModels
{
    public class ReportViewModel
    {
        public string EndDate { get; set; }
        public string StartDate { get; set; }

        public List<UserProcedureViewModel> UserProcedureViewModels { get; set; }
    }
}
