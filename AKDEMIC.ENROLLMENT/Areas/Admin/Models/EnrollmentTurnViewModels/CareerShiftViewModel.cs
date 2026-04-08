using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentTurnViewModels
{
    public class CareerShiftViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Escuela Profesional", Prompt = "Escuela")]
        public Guid CareerId { get; set; }

        //[Required]
        //public Guid EnrollmentShiftId { get; set; }

        [Required]
        [Display(Name = "Horario primer turno", Prompt = "Horario")]
        public string StartDateTime { get; set; }

        [Required]
        [Display(Name = "Horario ultimo turno", Prompt = "Horario")]
        public string EndDateTime { get; set; }
    }
}
