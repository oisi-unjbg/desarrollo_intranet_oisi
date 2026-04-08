using System.Collections.Generic;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserExternalProcedureDependencyReportViewModels.PdfViewModels
{
    public class ReportViewModel
    {
        public string Img { get; set; }
        public DependencyViewModel DependencyViewModel { get; set; }
        public List<UserExternalProcedureViewModel> UserExternalProcedureViewModels { get; set; }
    }
}
