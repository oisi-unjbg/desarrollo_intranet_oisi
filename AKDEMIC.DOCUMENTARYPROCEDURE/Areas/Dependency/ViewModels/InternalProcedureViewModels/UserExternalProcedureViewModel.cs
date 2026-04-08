using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.InternalProcedureViewModels
{
    public class UserExternalProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid DependencyId { get; set; }
        public Guid ExternalProcedureId { get; set; }
        public Guid ExternalUserId { get; set; }
        public Guid? PaymentId { get; set; }
        public Guid? TermId { get; set; }
        public Guid? UserInternalProcedureId { get; set; }

        [Required]
        public int Status { get; set; } = 1;
        public string Observation { get; set; }
    }
}
