using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.ExchangeRateViewModels
{
    public class ExchangeRateViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Fecha")]
        public string Date { get; set; }

        [Required]
        [Display(Name = "Compra")]
        public decimal PurchasePrice { get; set; }

        [Required]
        [Display(Name = "Venta")]
        public decimal SalePrice { get; set; }

    }
}
