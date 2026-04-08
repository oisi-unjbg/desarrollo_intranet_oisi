using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseViewModels
{
    public class CourseViewModel
    {
        [Display(Name = "Id")]
        public Guid? Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre", Prompt = "Nombre")]
        public string Name { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Código", Prompt = "Código")]
        public string Code { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Créditos", Prompt = "Créditos")]
        public decimal Credits { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tipo de Curso", Prompt = "Tipo de Curso")]
        public Guid CourseTypeId { get; set; }

        [Display(Name = "Área", Prompt = "Área")]
        public Guid? AreaId { get; set; }

        [Display(Name = "Escuela Profesional", Prompt = "Escuela")]
        public Guid? CareerId { get; set; }

        [Display(Name = "Programa académico", Prompt = "Programa")]
        public Guid? AcademicProgramId { get; set; }

        [Display(Name = "Componente", Prompt = "Componente")]
        public Guid ComponentId { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(0, int.MaxValue, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.RANGE)]
        [Display(Name = "Horas de Práctica", Prompt = "Horas de Práctica")]
        public byte PracticalHours { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(0, int.MaxValue, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.RANGE)]
        [Display(Name = "Horas de Teoría", Prompt = "Horas de Teoría")]
        public byte TheoreticalHours { get; set; }
    }
}
