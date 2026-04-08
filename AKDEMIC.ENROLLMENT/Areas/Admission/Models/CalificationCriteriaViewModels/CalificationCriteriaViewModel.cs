using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admission.Models.CalificationCriteriaViewModels
{
    public class CalificationCriteriaViewModel
    {
        public Guid Id { get; set; }
        
        [Required(ErrorMessage ="El campo '{0}' es obligatorio")]
        [Display(Name="Nombre")]
        public string Name { get; set; }

        [Required(ErrorMessage = "El campo '{0}' es obligatorio")]
        [Display(Name = "Puntaje")]
        public decimal Score { get; set; }
    }
}
