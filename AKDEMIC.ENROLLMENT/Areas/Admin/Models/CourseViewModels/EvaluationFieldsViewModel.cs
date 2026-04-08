using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.ENROLLMENT.Helpers;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseViewModels
{
    public class EvaluationFieldsViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "CursoPeriodo")]
        public Guid CourseTermId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 100, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.RANGE)]
        [Display(Name = "Porcentaje")]
        public int Percentage { get; set; }

        [Display(Name = "Es Recuperable")]
        public bool Retrievable { get; set; }
    }
}
