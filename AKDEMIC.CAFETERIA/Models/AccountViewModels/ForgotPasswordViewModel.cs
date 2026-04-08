using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.CAFETERIA.Models.AccountViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
