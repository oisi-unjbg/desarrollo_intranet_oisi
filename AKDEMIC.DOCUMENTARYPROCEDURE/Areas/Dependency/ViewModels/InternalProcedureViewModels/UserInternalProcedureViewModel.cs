using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.InternalProcedureViewModels
{
    public class UserInternalProcedureViewModel
    {
        public Guid Id { get; set; }
        public Guid DependencyId { get; set; }
        public Guid InternalProcedureId { get; set; }
        public string UserId { get; set; }

        public string Observation { get; set; }

        [Required]
        public int Status { get; set; } = 1;

        public DependencyViewModel DependencyViewModel { get; set; }
        public InternalProcedureViewModel InternalProcedureViewModel { get; set; }
        public UserViewModel UserViewModel { get; set; }
    }
}
