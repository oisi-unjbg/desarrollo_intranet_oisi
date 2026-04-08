using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.ESCALAFON.Helpers;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.WorkerLaborCategoryViewModels
{
    public class WorkerLaborCategoryViewModel
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [StringLength(maximumLength: 100, MinimumLength = 1, ErrorMessage = "El nombre no puede exceder los 100 caracteres")]
        [Display(Name = "Name", Prompt = "Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Range(ConstantHelpers.STATES.INACTIVE, ConstantHelpers.STATES.ACTIVE, ErrorMessage = "El estado seleccionado no es valido")]
        [Display(Name = "Status", Prompt = "Status")]
        public byte Status { get; set; }

        public Guid WorkerLaborRegimenId { get; set; }
    }
}
