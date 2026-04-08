using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.SERVER.ViewModels.Account
{
    public class ResetEmailViewModel
    {
        [Required]
        public string Email { get; set; }
    }
}
