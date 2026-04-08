using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.ESCALAFON.Helpers;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.AcademicDepartmentViewModels
{
    public class AcademicDepartmentViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        public Guid Faculty { get; set; }

        public Guid? Career { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [StringLength(maximumLength: 100, MinimumLength = 4, ErrorMessage = "Debe escribir un nombre de mínimo 4 caracteres y máximo 100")]
        public string Name { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Range(ConstantHelpers.STATES.INACTIVE, ConstantHelpers.STATES.ACTIVE, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.RANGE)]
        public byte Status { get; set; }
    }
}
