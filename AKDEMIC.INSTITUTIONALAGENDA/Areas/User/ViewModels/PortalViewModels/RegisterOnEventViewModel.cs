using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.INSTITUTIONALAGENDA.Areas.User.ViewModels.PortalViewModels
{
    public class RegisterOnEventViewModel
    {
        [Required]
        public Guid EventId { get; set; }
        [Required]
        public string Names { get; set; }
        public string SurNames { get; set; }
        [Required]
        public string DocumentOfIdentification { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
    }
}