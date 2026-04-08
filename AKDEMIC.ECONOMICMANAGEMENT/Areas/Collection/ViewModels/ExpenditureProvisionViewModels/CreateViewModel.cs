using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Collection.ViewModels.ExpenditureProvisionViewModels
{
    public class CreateViewModel
    {
        [Required]
        [Display(Name = "Código SIAF")]
        public string Code { get; set; }

        [Required]
        [Display(Name = "Documento referencia")]
        public string ReferenceDocument { get; set; }

        [Required]
        [Display(Name = "Orden")]
        public string Order { get; set; }

        [Required]
        [Display(Name = "Concepto")]
        public string Concept { get; set; }

        [Required]
        [Display(Name = "Monto")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Centro de costo")]
        public Guid DependencyId { get; set; }
        
        [Required]
        [Display(Name = "Mes de pago")]
        public string Date { get; set; }
    }
}
