using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.VIRTUALDIRECTORY.ViewModels.AccountViewModels
{
    public class LoginViewModel
    {
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Recordarme")]
        public bool RememberMe { get; set; }

        [Required]
        public string UserName { get; set; }
    }
}
