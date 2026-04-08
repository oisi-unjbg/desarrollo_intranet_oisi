using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.ESCALAFON.Helpers;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.WorkerManagementPositionViewModels
{
    public class WorkerManagementPositionViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [StringLength(maximumLength: 50, MinimumLength = 4, ErrorMessage = "Debe escribir un código de mínimo 4 caracteres y máximo 50")]
        [Display(Name = "Code", Prompt = "Code")]
        public string Code { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [StringLength(maximumLength: 100, MinimumLength = 4, ErrorMessage = "Debe escribir un nombre de mínimo 4 caracteres y máximo 100")]
        [Display(Name = "Name", Prompt = "Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Range(ConstantHelpers.STATES.INACTIVE, ConstantHelpers.STATES.ACTIVE, ErrorMessage = "El estado seleccionado es invalido")]
        [Display(Name = "Status", Prompt = "Status")]
        public byte Status { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Display(Name = "Dependency", Prompt = "Dependency")]
        public Guid Dependency { get; set; }
    }
}
