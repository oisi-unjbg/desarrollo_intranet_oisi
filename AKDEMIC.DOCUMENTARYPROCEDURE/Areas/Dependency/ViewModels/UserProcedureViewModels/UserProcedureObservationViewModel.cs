using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserProcedureViewModels
{
    public class UserProcedureObservationViewModel
    {
        public Guid Id { get; set; }

        public string UserId { get; set; }
        public Guid UserProcedureId { get; set; }

        [Required]
        public string Observation { get; set; }
        public int Status { get; set; } = 1;

        public UserViewModel UserViewModel { get; set; }
        public UserProcedureViewModel UserProcedureViewModel { get; set; }
    }
}
