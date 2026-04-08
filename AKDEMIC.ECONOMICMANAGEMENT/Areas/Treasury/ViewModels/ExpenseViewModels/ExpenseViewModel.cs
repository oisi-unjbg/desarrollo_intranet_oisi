using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.ExpenseViewModels
{
    public class ExpenseViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Código SIAF")]
        public string Code { get; set; }
        
        [Required]
        [Display(Name = "Recibo")]
        public string Invoice { get; set; }

        [Display(Name = "Documento referencia")]
        public string ReferenceDocument { get; set; }

        [Required]
        [Display(Name = "Orden")]
        public string Order { get; set; }

        [Required]
        [Display(Name = "Concepto")]
        public string Concept { get; set; }

        [Required]
        [Display(Name = "Fecha")]
        public string Date { get; set; }

        [Required]
        [Display(Name = "Mes pago")]
        public string Month { get; set; }

        [Required]
        [Display(Name = "Monto")]
        public decimal Amount { get; set; }

        [Required]
        [Display(Name = "Centro de costo")]
        public Guid DependencyId { get; set; }

        [Display(Name = "Comentario")]
        public string Comment { get; set; }

        [Required]
        [Display(Name = "Tipo")]
        public byte TypeId { get; set; }

        [Display(Name = "Asociar a orden")]
        public bool RelateExpenseToOrder { get; set; }

        [Display(Name = "Orden relacionada")]
        public Guid? RelatedOrderId { get; set; }
    }
}
