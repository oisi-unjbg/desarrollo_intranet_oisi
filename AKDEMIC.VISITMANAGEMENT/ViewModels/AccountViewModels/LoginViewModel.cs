using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.VISITMANAGEMENT.ViewModels.AccountViewModels
{
    public class LoginViewModel
    {
        /*[Required]
        [EmailAddress]
        public string Email { get; set; }*/

        [Required]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }
    }
}
