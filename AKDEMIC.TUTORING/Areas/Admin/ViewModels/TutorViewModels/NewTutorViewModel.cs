using AKDEMIC.CORE.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutorViewModels
{
    public class NewTutorViewModel
    {
        [Display(Name = "Tipo de Tutor")]
        public byte Type { get; set; }
        [Display(Name = "Profesor", Prompt = "Profesor")]
        public string TeacherId { get; set; }
        [Display(Name = "Alumno", Prompt = "Alumno")]
        public string StudentId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Escuela Profesional", Prompt = "Escuela Profesional")]
        public Guid CareerId { get; set; }

        [Display(Name = "Departamento Académico", Prompt = "Departamento Académico")]
        public Guid AcademicDepartmentId { get; set; }

        public Guid? CareerHiddenId { get; set; }
    }
}
