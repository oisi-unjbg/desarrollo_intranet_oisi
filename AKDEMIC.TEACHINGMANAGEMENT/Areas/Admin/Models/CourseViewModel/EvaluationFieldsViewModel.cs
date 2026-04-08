using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CourseViewModels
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

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Unidad", Prompt = "Unidad")]
        public Guid UnitId { get; set; }

        [Display(Name = "Tipo de evaluación", Prompt = "Tipo de evaluación")]
        public Guid? EvaluationTypeId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Semana", Prompt = "Semana")]
        public int Week { get; set; }
        [Display(Name = "Descripción", Prompt = "Descripción")]
        public string Description { get; set; }


        [Display(Name = "Es Recuperable")]
        public bool Retrievable { get; set; }

        public Guid CourseId { get; set; }
        public Guid TermId { get; set; }
        public bool EvaluationByUnits { get; set; }

    }
}
