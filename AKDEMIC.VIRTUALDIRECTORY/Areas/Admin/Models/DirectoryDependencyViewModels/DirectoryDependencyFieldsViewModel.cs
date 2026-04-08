using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.VIRTUALDIRECTORY.Areas.Admin.Models.DirectoryDependencyViewModels
{
    public class DirectoryDependencyFieldsViewModel
    {
        [Required(ErrorMessage = "Debe seleccionar el '{0}'")]
        [Display(Name = "Nombre del Área")]
        public Guid DependencyId { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [StringLength(maximumLength: 9, MinimumLength = 9, ErrorMessage = "El campo '{0}' debe tener {1} dígitos")]
        [RegularExpression("[1-9][0-9]*", ErrorMessage = "{0} no válido")]
        [Display(Name = "Teléfono")]
        public string PhoneNumber { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [StringLength(maximumLength: 4, MinimumLength = 3, ErrorMessage = "El campo '{0}' debe tener {1} dígitos")]
        [RegularExpression("[1-9][0-9]*", ErrorMessage = "{0} no válido")]
        [Display(Name = "Anexo")]
        public string Annex { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [DataType(DataType.EmailAddress)]
        [EmailAddress(ErrorMessage = "{0} no válido")]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un '{0}'")]
        [Display(Name = "Cargo")]
        public byte ChargeId { get; set; }
    }
}
