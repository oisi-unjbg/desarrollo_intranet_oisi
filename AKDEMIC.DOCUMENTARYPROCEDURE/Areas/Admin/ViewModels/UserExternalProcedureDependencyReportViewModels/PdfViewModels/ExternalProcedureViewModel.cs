using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserExternalProcedureDependencyReportViewModels.PdfViewModels
{
    public class ExternalProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid? ClassifierId { get; set; }
        public Guid DependencyId { get; set; }

        public string Code { get; set; }
        public string Comment { get; set; }

        [Required]
        public decimal Cost { get; set; }

        [Required]
        public string Name { get; set; }
    }
}
