using AKDEMIC.CORE.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.TeacherDedicationViewModels
{
    public class TeacherDedicationViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.REQUIRED)]
        [Range(ConstantHelpers.STATES.INACTIVE, ConstantHelpers.STATES.ACTIVE, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION_LANGUAGES.RANGE)]
        [Display(Name = "Status", Prompt = "Status")]
        public byte Status { get; set; }


        [Required]
        [Display(Name = "Max Horas Lectivas")]
        public decimal MaxLessonHours { get; set; }

        [Required]
        [Display(Name = "Min Horas Lectivas")]
        public decimal MinLessonHours { get; set; }

        [Required]
        [Display(Name = "Max Horas No Lectivas")]
        public decimal MaxNoLessonHours { get; set; }

        [Required]
        [Display(Name = "Min Horas No Lectivas")]
        public decimal MinNoLessonHours { get; set; }

        public Guid WorkerLaborRegimenId { get; set; }
    }
}
