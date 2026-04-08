using AKDEMIC.CORE.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.RESOLUTIVEACTS.Areas.Office.ViewModels.ResolutionCategory
{
    public class ResolutionCategoryViewModel
    {
        public Guid? Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre", Prompt = "Ingrese nombre de la categoria.")]
        public string Name { get; set; }
    }
}
