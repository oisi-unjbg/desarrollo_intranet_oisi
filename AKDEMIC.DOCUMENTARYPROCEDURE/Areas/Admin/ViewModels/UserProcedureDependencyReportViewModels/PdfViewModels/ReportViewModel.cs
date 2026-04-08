using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserProcedureDependencyReportViewModels.PdfViewModels
{
    public class ReportViewModel
    {
        public DependencyViewModel DependencyViewModel { get; set; }
        public List<UserProcedureViewModel> UserProcedureViewModels { get; set; }
    }
}
