using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserInternalProcedureDependencyReportViewModels.PdfViewModels
{
    public class ReportViewModel
    {
        public string Img { get; set; }
        public DependencyViewModel DependencyViewModel { get; set; }
        public List<UserInternalProcedureViewModel> UserInternalProcedureViewModels { get; set; }
    }
}
