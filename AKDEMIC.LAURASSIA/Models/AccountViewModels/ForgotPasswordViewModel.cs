using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.LAURASSIA.Models.AccountViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "El campo es obligatorio")]
        [EmailAddress]
        public string Email { get; set; }

        public string UserId { get; set; }
    }

    public class ForgotPassowrdDefaultViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        public string UserName { get; set; }
    }
}
