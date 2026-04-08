using AKDEMIC.CORE.Helpers;
using AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Models.CourseViewModel;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.Models.CourseViewModels
{
    public class CourseEditViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Id")]
        public Guid Id { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(0, int.MaxValue, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.RANGE)]
        [Display(Name = "Horas de Práctica", Prompt = "Horas de Práctica")]
        public byte PracticalHours { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(0, int.MaxValue, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.RANGE)]
        [Display(Name = "Horas de Teoría", Prompt = "Horas de Teoría")]
        public byte TheoreticalHours { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(0, int.MaxValue, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.RANGE)]
        [Display(Name = "Horas Virtuales", Prompt = "Horas Virtuales")]
        public byte VirtualHours { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(0, int.MaxValue, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.RANGE)]
        [Display(Name = "Horas Seminario", Prompt = "Horas Seminario")]
        public byte SeminarHours { get; set; }

        //[Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(0, int.MaxValue, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.RANGE)]
        [Display(Name = "Total de Horas", Prompt = "Total de Horas")]
        public int TotalHours => TheoreticalHours + PracticalHours + VirtualHours + SeminarHours;

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Componente")]
        public Guid CourseComponentId { get; set; }

        [Display(Name = "Profesor")]
        public string CoordinatorTeacherId { get; set; }

        public string TermName { get; set; }

        public string CourseCode { get; set; }
        public bool IsCoordinator { get; set; }

        public string CourseName { get; set; }

        public Guid CourseId { get; set; }

        public SectionViewModel Section { get; set; }

        public EvaluationViewModel Evaluation { get; set; }

        public bool hasEvaluations { get; set; }
    }
}