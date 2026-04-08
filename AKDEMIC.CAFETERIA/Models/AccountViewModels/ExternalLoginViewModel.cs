using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.CAFETERIA.Models.AccountViewModels
{
    public class ExternalLoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
