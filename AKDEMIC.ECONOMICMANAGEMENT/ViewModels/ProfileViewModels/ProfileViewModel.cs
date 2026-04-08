using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.ViewModels.ProfileViewModels
{
    public class ProfileViewModel
    {
        [Display(Name = "Foto")]
        public string UrlPicture { get; set; }

        [Display(Name = "Nombre", Prompt = "Nombre")]
        public string Name { get; set; }

        [Display(Name = "Apellido Paterno", Prompt = "Apellido Paterno")]
        public string PaternalSurname { get; set; }

        [Display(Name = "Apellido Materno", Prompt = "Apellido Materno")]
        public string MaternalSurname { get; set; }

        [Display(Name = "Correo", Prompt = "Correo")]
        public string Email { get; set; }

        [Display(Name = "DNI", Prompt = "DNI")]
        public string Dni { get; set; }

        [Display(Name = "Fecha de Nacimiento", Prompt = "Fecha de Nacimiento")]
        public string BirthDate { get; set; }

        [Display(Name = "Fecha de Nacimiento", Prompt = "Fecha de Nacimiento")]
        public string UserName { get; set; }

        [Display(Name = "Estado Civil", Prompt = "Estado Civil")]
        public string Sex { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Correo Personal", Prompt = "Correo Personal")]
        public string PersonalEmail { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Teléfono", Prompt = "Teléfono")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Estado Civil", Prompt = "Estado Civil")]
        public byte CivilStatus { get; set; }

        [Display(Name = "Departamento", Prompt = "Departamento")]
        public string Department { get; set; }

        [Display(Name = "Departamento", Prompt = "Departamento")]
        public string Province { get; set; }

        [Display(Name = "Distrito", Prompt = "Distrito")]
        public string District { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Dirección", Prompt = "Dirección")]
        public string Address { get; set; }

        [Display(Name = "Carrera", Prompt = "Carrera")]
        public string CareerName { get; set; }

        [Display(Name = "Oficina", Prompt = "Oficina")]
        public string Area { get; set; }

        [DataType(DataType.Upload)]
        [Extensions(ConstantHelpers.DOCUMENTS.FILE_EXTENSION_GROUP.IMAGES, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        [Display(Name = "Foto")]
        public IFormFile Picture { get; set; }
    }
}
