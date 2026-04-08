using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserProcedureReportViewModels.PdfViewModels
{
    public class ReportViewModel
    {
        public ProcedureViewModel ProcedureViewModel { get; set; }
        public List<UserProcedureViewModel> UserProcedureViewModels { get; set; }
    }
}
