using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.PREUNIVERSITARY.ViewModels.AccountViewModels
{
    public class ExternalLoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
