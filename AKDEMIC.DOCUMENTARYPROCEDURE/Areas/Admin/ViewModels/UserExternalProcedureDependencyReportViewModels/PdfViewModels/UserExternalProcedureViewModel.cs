using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserExternalProcedureDependencyReportViewModels.PdfViewModels
{
    public class UserExternalProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid? DependencyId { get; set; }
        public Guid? PaymentId { get; set; }
        public Guid ExternalProcedureId { get; set; }
        public Guid? TermId { get; set; }
        public string ExternalUserId { get; set; }

        [Required]
        public int Status { get; set; } = 1;
        public string Observation { get; set; }

        public string ParsedCreatedAt { get; set; }

        public DependencyViewModel DependencyViewModel { get; set; }
        public PaymentViewModel PaymentViewModel { get; set; }
        public ExternalProcedureViewModel ExternalProcedureViewModel { get; set; }
        public TermViewModel TermViewModel { get; set; }
        public ExternalUserViewModel ExternalUserViewModel { get; set; }
    }
}
