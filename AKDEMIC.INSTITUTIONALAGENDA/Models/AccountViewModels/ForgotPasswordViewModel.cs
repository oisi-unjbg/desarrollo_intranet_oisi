using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.INSTITUTIONALAGENDA.Models.AccountViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
