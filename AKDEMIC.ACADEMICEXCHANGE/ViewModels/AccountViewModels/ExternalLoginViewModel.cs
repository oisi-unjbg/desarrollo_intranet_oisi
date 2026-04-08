using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ACADEMICEXCHANGE.ViewModels.AccountViewModels
{
    public class ExternalLoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
