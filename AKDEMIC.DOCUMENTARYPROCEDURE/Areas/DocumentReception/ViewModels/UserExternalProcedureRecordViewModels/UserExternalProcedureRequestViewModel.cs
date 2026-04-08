using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.DocumentReception.ViewModels.UserExternalProcedureRecordViewModels
{
    public class UserExternalProcedureRequestViewModel
    {
        [Required]
        public Guid UserId { get; set; }

        [Required]
        public Guid ExternalProcedureId { get; set; }

        [Required]
        public Guid DependencyId { get; set; }
    }
}
