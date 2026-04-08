using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.VIRTUALDIRECTORY.ViewModels.AccountViewModels
{
    public class ExternalLoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
