using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.CAFETERIA.ViewModels.AccountViewModels
{
    public class ExternalLoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
