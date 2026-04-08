using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.UserExternalProcedureViewModels
{
    public class UserExternalProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid? DependencyId { get; set; }
        public Guid ExternalProcedureId { get; set; }
        public Guid ExternalUserId { get; set; }
        public Guid? PaymentId { get; set; }
        public Guid? TermId { get; set; }
        public Guid? InternalProcedureId { get; set; }

        public Guid? UserInternalProcedureId { get; set; }
        public string StatusStr { get; set; }
        [Required]
        public int Status { get; set; } = 1;
        public int StatusInternal { get; set; }
        public string Observation { get; set; }

        public DependencyViewModel DependencyViewModel { get; set; }
        public ExternalProcedureViewModel ExternalProcedureViewModel { get; set; }
        public ExternalUserViewModel ExternalUserViewModel { get; set; }
        public TermViewModel TermViewModel { get; set; }

        public UITViewModel UITViewModel { get; set; }
        public UserExternalProcedureRecordViewModel UserExternalProcedureRecordViewModel { get; set; }
    }
}
