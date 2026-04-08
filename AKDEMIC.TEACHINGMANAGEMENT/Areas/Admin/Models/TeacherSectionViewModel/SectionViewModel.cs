using AKDEMIC.CORE.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherSectionViewModel
{
    public class SectionViewModel
    {
        public Guid CourseId { get; set; }
        public Guid TermId { get; set; }
        public Guid? SectionId { get; set; }
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Código")]
        public string Code { get; set; }
        [Display(Name = "Profesor(es)")]
        public List<string> TeachersId { get; set; } = new List<string>();
        [Display(Name = "Profesor Principal")]
        public List<string> PrincipalTeacherId { get; set; } = new List<string>();
        [Range(0, byte.MaxValue, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.RANGE)]
        [Display(Name = "Vacantes")]
        public byte Vacancies { get; set; }
    }
}
