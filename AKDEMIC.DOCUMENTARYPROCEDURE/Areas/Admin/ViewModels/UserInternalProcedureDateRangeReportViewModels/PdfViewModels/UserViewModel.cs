using System.ComponentModel.DataAnnotations.Schema;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserInternalProcedureDateRangeReportViewModels.PdfViewModels
{
    public class UserViewModel
    {
        public string Id { get; set; }

        [NotMapped]
        public string FullName { get; set; }
    }
}
