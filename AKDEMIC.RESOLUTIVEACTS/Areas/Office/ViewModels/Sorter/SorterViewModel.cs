using AKDEMIC.CORE.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.RESOLUTIVEACTS.Areas.Office.ViewModels.Sorter
{
    public class SorterViewModel
    {
        public Guid? Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre", Prompt = "Ingrese nombre de la clasificación.")]
        public string Name { get; set; }
    }
}
