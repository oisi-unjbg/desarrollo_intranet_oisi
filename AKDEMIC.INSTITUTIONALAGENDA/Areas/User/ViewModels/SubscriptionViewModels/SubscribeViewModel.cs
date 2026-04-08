using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.INSTITUTIONALAGENDA.Areas.User.ViewModels.SubscriptionViewModels
{
    public class SubscribeViewModel
    {
        [Required]
        public string Names { get; set; }
        public string SurNames { get; set; }
        [Required]
        public string DocumentOfIdentification { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
    }
}