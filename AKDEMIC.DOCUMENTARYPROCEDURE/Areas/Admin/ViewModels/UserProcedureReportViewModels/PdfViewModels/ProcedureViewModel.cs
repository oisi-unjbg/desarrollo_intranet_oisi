using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserProcedureReportViewModels.PdfViewModels
{
    public class ProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid? ProcedureCategoryId { get; set; }
        public Guid? ProcedureSubcategoryId { get; set; }

        [Required]
        public string Name { get; set; }
        public string Code { get; set; }

        [Required]
        [Range(0, int.MaxValue)]
        public int Duration { get; set; }

        [Required]
        public int Score { get; set; }
        public string Accounting { get; set; }
        public string LegalBase { get; set; }

        public ProcedureCategoryViewModel ProcedureCategoryViewModel { get; set; }
        public ProcedureSubcategoryViewModel ProcedureSubcategoryViewModel { get; set; }
    }
}
