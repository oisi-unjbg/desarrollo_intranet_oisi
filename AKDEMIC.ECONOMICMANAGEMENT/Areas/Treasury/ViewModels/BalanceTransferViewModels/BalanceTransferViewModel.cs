using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.BalanceTransferViewModels
{
    public class BalanceTransferViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Centro destino")]
        public Guid ToId { get; set; }

        [Display(Name = "Centro de origen")]
        public Guid FromId { get; set; }

        [Display(Name = "Monto")]
        public decimal Amount { get; set; }

        [Display(Name = "Tipo de transferencia")]
        public byte Type { get; set; }

        [Display(Name = "Tipo de transferencia CUT")]
        public byte CutType { get; set; }

        [Display(Name = "Documento referencia")]
        public string ReferenceDocument { get; set; }

        [Display(Name = "Orden")]
        public string Order { get; set; }

        [Display(Name = "Concepto")]
        public string Concept { get; set; }

        [Display(Name = "Fecha")]
        public string Date { get; set; }

        [Display(Name = "Centro de costo")]
        public Guid DependencyId { get; set; }
    }
}
