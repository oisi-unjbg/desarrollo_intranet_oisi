using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.UserExternalProcedureViewModels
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

        public int GeneratedId { get; set; }

        /*public DependencyViewModel DependencyViewModel { get; set; }
        public ExternalProcedureViewModel ExternalProcedureViewModel { get; set; }
        public ExternalUserViewModel ExternalUserViewModel { get; set; }
        public PaymentViewModel PaymentViewModel { get; set; }
        public TermViewModel TermViewModel { get; set; }
        public UserInternalProcedureViewModel UserInternalProcedureViewModel { get; set; }*/

        public Dictionary<string, int> UserExternalProcedureStatusIndices { get; set; }
        public Dictionary<int, string> UserExternalProcedureStatusValues { get; set; }
    }
}
