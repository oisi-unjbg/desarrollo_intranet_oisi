using AKDEMIC.TEACHINGMANAGEMENT.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Models.NonTeachingLoadViewModels
{
    public class NonTeachingLoadViewModel
    {
        [Display(Name = "Id")]
        public Guid? Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Denominación", Prompt = "Denominación")]
        public string Name { get; set; }

        [Display(Name = "Resolución", Prompt = "Resolución")]
        public string Resolution { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Ubicación", Prompt = "Ubicación")]
        public string Location { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha de Inicio", Prompt = "Fecha de Inicio")]
        public string StartDate { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fecha de Término", Prompt = "Fecha de Término")]
        public string EndDate { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Minutos", Prompt = "Minutos")]
        public int Minutes { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tipo de Carga", Prompt = "Tipo de Carga")]
        public Guid TeachingLoadTypeId { get; set; }

        [Display(Name = "Tipo de Subcarga", Prompt = "Tipo de Subcarga")]
        public Guid? TeachingLoadSubTypeId { get; set; }

        public string TeachingLoadType { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "¿Asociar curso?")]
        public bool HasRelatedCourse { get; set; }

        [Display(Name = "Curso Relacionado", Prompt = "Curso Relacionado")]
        public Guid? RelatedCourseId { get; set; }

        public string RelatedCourse { get; set; }
    }
}
