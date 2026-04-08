using System;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.ConceptViewModels
{
    public class ConceptViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [DisplayName("Clasificador de ingresos")]
        public Guid ClassifierId { get; set; }

        [Required]
        [DisplayName("Código")]
        public string Code { get; set; }

        [Required]
        [DisplayName("Código en banco")]
        public string BankCode { get; set; }

        [Required]
        [DisplayName("Concepto")]
        public string Description { get; set; }

        [Required]
        [DisplayName("Plan contable")]
        public Guid AccountingPlan { get; set; }

        [Required]
        [DisplayName("Cuenta corriente")]
        public Guid CurrentAccount { get; set; }

        [Required]
        [DisplayName("Costo")]
        public decimal Amount { get; set; }

        [Required]
        [DisplayName("Es gravado")]
        public bool IsTaxed { get; set; } = false;

        [Required]
        [DisplayName("¿Está habilitado?")]
        public bool IsEnabled { get; set; } = true;

        [Required]
        [DisplayName("Centro de costo")]
        public Guid DependencyId { get; set; }

        [DisplayName("Concepto afecto a división")]
        public bool IsDividedAmount { get; set; }

        [DisplayName("Distribución de Ingresos")]
        public Guid? ConceptDistributionId { get; set; }

        [DisplayName("¿Es un monto fijo?")]
        public bool IsFixedAmount { get; set; }

        [DisplayName("¿Es un concepto tarifario?")]
        public bool IsTariff { get; set; }

        public bool IsContasoftEnabled { get; set; }

        [DisplayName("Concepto relacionado Contasoft")]
        public string ContasoftConceptId { get; set; }

        public string ContasoftConceptName { get; set; }

        //[Required]
        //[DisplayName("Cajero")]
        //public string CashierId { get; set; }
        //public List<SelectListItem> Cashiers { get; set; } = new List<SelectListItem> { new SelectListItem { Value = "", Text = " - Seleccionar Cajero - " } };
    }
}
