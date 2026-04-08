using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.LAURASSIA.Models.AccountViewModels
{
    public class ResetPasswordViewModel
    {
        [EmailAddress]
        public string Email { get; set; }

        [StringLength(100, ErrorMessage = "LenghtPassword")]
        [DataType(DataType.Password)]
        [Display(Name = "Password")]
        public string Password { get; set; }

        [DataType(DataType.Password)]
        [Display(Name = "Confirm password")]
        [Compare("Password", ErrorMessage = "PasswordFieldDoesntMatch")]
        public string ConfirmPassword { get; set; }

        [Required]
        public string UserId { get; set; }

        public string Code { get; set; }

        public bool Change { get; set; }
    }
}
