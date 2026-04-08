using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PettyCashBookViewModels
{
    public class BankDepositViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Fecha")]
        public string Date { get; set; }

        [Display(Name = "Número")]
        public string Number { get; set; }

        [Display(Name = "Cuenta corriente")]
        public Guid CurrentAccountId { get; set; }

        [Display(Name = "Importe (S/.)")]
        public decimal Amount { get; set; }

        [Display(Name = "Detalle")]
        public string Description { get; set; }

        public Guid PettyCashBookId { get; set; }

    }
}
