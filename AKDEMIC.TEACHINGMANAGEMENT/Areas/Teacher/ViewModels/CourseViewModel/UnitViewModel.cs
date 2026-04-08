using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Models.CourseViewModel
{
    public class UnitViewModel
    {
        public Guid? Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Sílabo", Prompt = "Sílabo")]
        public Guid SylabusId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre", Prompt = "Nombre")]
        public string Name { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Inicio", Prompt = "Inicio")]
        public int WeekNumberStart { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fin", Prompt = "Fin")]
        public int WeekNumberEnd { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Porcentaje", Prompt = "Fin")]
        public int AcademicProgressPercentage { get; set; }
        public int Number { get; set; }
        [Display(Name = "¿Unidades Equivalentes?")]
        public bool EquivalentUnits { get; set; }

        public IList<UnitActivityViewModel> UnitActivities { get; set; }

        public IList<UnitResourceViewModel> UnitResources { get; set; }

        public bool IsCoordinator { get; set; }
    }
}