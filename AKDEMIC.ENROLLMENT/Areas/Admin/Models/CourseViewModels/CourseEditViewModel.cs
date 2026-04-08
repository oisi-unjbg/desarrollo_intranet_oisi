using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseViewModels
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
        [Display(Name = "Horas de Seminario", Prompt = "Horas de Seminario")]
        public byte SeminarHours { get; set; }

        public string TermName { get; set; }
            
        public string CourseCode { get; set; }

        public string CourseName { get; set; }

        public Guid CourseId { get; set; }
        public Guid TermId { get; set; }

        public SectionViewModel Section { get; set; }

        public EvaluationViewModel Evaluation { get; set; }
    }
}
