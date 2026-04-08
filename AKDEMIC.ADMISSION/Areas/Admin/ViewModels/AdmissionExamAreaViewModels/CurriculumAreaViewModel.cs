using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.AdmissionExamAreaViewModels
{
    public class CurriculumAreaViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = CORE.Helpers.ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre", Prompt = "Nombre")]
        public string Name { get; set; }

        [Display(Name = "Id")]
        public Guid? Id { get; set; }

        [Required(ErrorMessage = CORE.Helpers.ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Facultades", Prompt = "Facultades")]
        public IList<Guid> FacultiesId { get; set; }
    }
}
