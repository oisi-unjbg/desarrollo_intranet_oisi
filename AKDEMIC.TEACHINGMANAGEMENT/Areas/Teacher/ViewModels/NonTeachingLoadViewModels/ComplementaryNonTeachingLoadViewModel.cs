using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Models.NonTeachingLoadViewModels
{
    public class ComplementaryNonTeachingLoadViewModel
    {
        [Display(Name = "Id")]
        public Guid? Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Minutos", Prompt = "Minutos")]
        public int Minutes { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tipo de Carga", Prompt = "Tipo de Carga")]
        public Guid TeachingLoadTypeId { get; set; }
    }
}
