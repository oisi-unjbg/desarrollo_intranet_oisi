using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserInternalProcedureDateRangeReportViewModels.PdfViewModels
{
    public class DependencyViewModel
    {
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }
    }
}
