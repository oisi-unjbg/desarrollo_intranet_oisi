using System.ComponentModel.DataAnnotations.Schema;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserExternalProcedureDependencyReportViewModels.PdfViewModels
{
    public class ExternalUserViewModel
    {
        public string Id { get; set; }

        [NotMapped]
        public string FullName { get; set; }
    }
}
