using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.PerformanceEvaluationViewModel
{
    public class PerformanceEvaluationViewModel
    {
        public Guid? Id { get; set; }
        [Display(Name = "Código", Prompt = "Ingresar código")]
        public string Code { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre", Prompt = "Ingresar nombre")]
        public string Name { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha inicio", Prompt = "Fecha inicio")]
        public string StartDate { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha Fin", Prompt = "Fecha fin")]
        public string EndDate { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Periodo Académico", Prompt = "Seleccione un periodo")]
        public Guid TermId { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Dirigido", Prompt = "Dirigido")]
        public byte Target { get; set; }
    }
}
