using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.LAURASSIA.Models.AccountViewModels
{
    public class ExternalLoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
