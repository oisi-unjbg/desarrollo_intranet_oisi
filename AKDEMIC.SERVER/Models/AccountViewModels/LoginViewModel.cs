using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.ENTITIES.Models.Generals;

namespace AKDEMIC.SERVER.Models.AccountViewModels
{
    public class LoginViewModel
    {
        //[Required]
        //[EmailAddress]
        //public string Email { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Display(Name = "Remember me?")]
        public bool RememberMe { get; set; }

        [Required]
        public string UserName { get; set; }

        public string System { get; set; }

        public byte SystemLogin { get; set; }
        public string Token { get; set; }
        public List<BeginningAnnouncement> BeginningAnnouncements { get; set; }
    }
}
