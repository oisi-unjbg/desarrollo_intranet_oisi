using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.COMPUTERSMANAGEMENT.ViewModels.AccountViewModels
{
    public class ExternalLoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
