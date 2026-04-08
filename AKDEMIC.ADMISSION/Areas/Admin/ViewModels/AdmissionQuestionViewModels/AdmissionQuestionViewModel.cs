using AKDEMIC.ADMISSION.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.AdmissionQuestionViewModels
{
    public class AdmissionQuestionViewModel
    {
        public Guid? Id { get; set; }

        [Display(Name = "Asignatura", Prompt = "Asignatura")]
        public Guid AdmissionSubjectId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Área", Prompt = "Área")]
        public Guid AdmissionSubjectAreaId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Pregunta", Prompt = "Pregunta")]
        public string Question { get; set; }
    }
}
