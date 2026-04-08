using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserInternalProcedureDateRangeReportViewModels.PdfViewModels
{
    public class ReportViewModel
    {
        public string EndDate { get; set; }
        public string StartDate { get; set; }

        public List<UserInternalProcedureViewModel> UserInternalProcedureViewModels { get; set; }
    }
}
