using AKDEMIC.CORE.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.VIRTUALDIRECTORY.Areas.Admin.Models.DirectoryDependencyViewModels
{
    public class DirectoryDependencyViewModel
    {
        //DependencyId
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Id")]
        public Guid Id { get; set; }

        [Display(Name = "Nombre del Área")]
        public string Name { get; set; }

        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "{0} no válido")]
        [Display(Name = "Correo del Área")]
        public string Email { get; set; }

        [StringLength(maximumLength: 9, MinimumLength = 9, ErrorMessage = "El campo '{0}' debe tener {1} dígitos")]
        [RegularExpression("[1-9][0-9]*", ErrorMessage = "{0} no válido")]
        [Display(Name = "Teléfono del Área")]
        public string PhoneNumber { get; set; }

        [StringLength(maximumLength: 4, MinimumLength = 4, ErrorMessage = "El campo '{0}' debe tener {1} dígitos")]
        [RegularExpression("[1-9][0-9]*", ErrorMessage = "{0} no válido")]
        [Display(Name = "Anexo del Área")]
        public string Annex { get; set; }

        public UserInChargeFieldsViewModel Fields { get; set; }
    }
}
