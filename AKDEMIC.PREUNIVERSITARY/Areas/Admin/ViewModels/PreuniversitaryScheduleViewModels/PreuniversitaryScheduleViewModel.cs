using AKDEMIC.PREUNIVERSITARY.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.ViewModels.PreuniversitaryScheduleViewModels
{
    public class PreuniversitaryScheduleViewModel
    {
        [Display(Name = "Id", Prompt = "Id")]
        public Guid? Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Grupo", Prompt = "Grupo")]
        public Guid PreuniversitaryGroupId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Día", Prompt = "Día")]
        public byte DayOfWeek { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Inicio", Prompt = "Inicio")]
        public string StartTime { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Fin", Prompt = "Fin")]
        public string EndTime { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Salón", Prompt = "Salón")]
        public Guid ClassroomId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Pabellón", Prompt = "Pabellón")]
        public Guid BuildingId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Sede", Prompt = "Sede")]
        public Guid CampusId { get; set; }
    }
}
