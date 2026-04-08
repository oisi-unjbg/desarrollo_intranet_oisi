using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.AcademicChangeViewMdel
{
    public class TeacherAcademicChargeViewModel
    {
        public Guid? Id { get; set; }
        [Display(Name ="¿Esta validado?")]
        public bool IsValidated { get; set; }
        [Display(Name = "Observaciones")]
        public string Observation { get; set; }
        public Guid TermId { get; set; }
        public string TeacherId { get; set; }
    }
}
