using AKDEMIC.PREUNIVERSITARY.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.ViewModels.PreuniversitaryScheduleViewModels
{
    public class PreuniversitaryGroupViewModel
    {
        [Display(Name = "Id")]
        public Guid? Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Curso")]
        public Guid CourseId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Código", Prompt = "Código")]
        public string Code { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Profesor", Prompt = "Profesor")]
        public string TeacherId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Capacidad", Prompt = "Capacidad")]
        public int Capacity { get; set; }
    }
}
