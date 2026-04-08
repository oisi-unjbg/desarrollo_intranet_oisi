using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.RESOLUTIVEACTS.ViewModels.AccountViewModels
{
    public class ExternalLoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
