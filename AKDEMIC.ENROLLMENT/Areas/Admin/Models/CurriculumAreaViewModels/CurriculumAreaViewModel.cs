using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.ENROLLMENT.Helpers;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CurriculumAreaViewModels
{
    public class CurriculumAreaViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre", Prompt = "Nombre")]
        public string Name { get; set; }

        [Display(Name = "Id")]
        public Guid? Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Facultades", Prompt = "Facultades")]
        public IList<Guid> FacultiesId { get; set; }
    }
}
