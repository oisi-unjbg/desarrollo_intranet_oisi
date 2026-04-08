using AKDEMIC.CORE.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherSectionViewModel
{
    public class ClassScheduleViewModel
    {
        public Guid? ClassScheduleId { get; set; }

        public string IgnoredTeacherIds { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Empieza")]
        [DataType(DataType.Time)]
        public string StartTime { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Termina")]
        [DataType(DataType.Time)]
        public string EndTime { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(0, 6, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.RANGE)]
        [Display(Name = "Día")]
        public int WeekDay { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Range(1, 4, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.RANGE)]
        [Display(Name = "Tipo de Sesión")]
        public int SessionType { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Sección")]
        public Guid SectionId { get; set; }

        [Display(Name = "Profesores")]
        public List<string> SelectedTeachers { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Aula")]
        public Guid ClassroomId { get; set; }

        [Display(Name = "Sede")]
        public Guid CampusId { get; set; }

        [Display(Name = "Grupo")]
        public Guid? SectionGroupId { get; set; }

        public bool DividedByGroups { get; set; }
    }
}
