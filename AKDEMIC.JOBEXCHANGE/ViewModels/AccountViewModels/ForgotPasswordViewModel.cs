using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.JOBEXCHANGE.ViewModels.AccountViewModels
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "El correo es obligatorio")]
        [EmailAddress]
        public string Email { get; set; }
        public string UserName { get; set; }
    }
}
