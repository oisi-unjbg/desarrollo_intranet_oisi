using AKDEMIC.ENTITIES.Models.Generals;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.LAURASSIA.Models.AccountViewModels
{
    public class LoginViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = "El campo es obligatorio")]
        public string Username { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = "El campo es obligatorio")]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        public List<BeginningAnnouncement> BeginningAnnouncements { get; set; }
    }
}
