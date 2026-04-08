using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ESCALAFON.ViewModels.AccountViewModels
{
    public class ExternalLoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
