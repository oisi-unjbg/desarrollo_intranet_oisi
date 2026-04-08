using AKDEMIC.CORE.Helpers;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ProfileViewModels
{
    public class PersonalDataViewModel
    {
        public string Id { get; set; }
        [Display(Name = "Género", Prompt = "Género")]
        public byte Sex { get; set; }
        [Display(Name = "Estado Civil", Prompt = "Estado Civil")]
        public byte CivilStatus { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Número de Contacto", Prompt = "Número de Contacto")]
        public string PhoneNumber { get; set; }
        [Display(Name = "Fecha de Nacimiento", Prompt = "Fecha de Nacimiento")]
        public string BirthDate { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Correo Electrónico", Prompt = "Correo Electrónico")]
        public string Email { get; set; }
    }
}
