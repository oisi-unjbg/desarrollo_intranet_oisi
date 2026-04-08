using System;

namespace AKDEMIC.INDICATORS.Areas.Admin.Models.VirtualPaymentViewModels
{
    public class VirtualPaymentViewModel
    {
        public Guid Id { get; set; }
        public string Dni { get; set; }
        public string Student { get; set; }
        public string CurrencyCode { get; set; }
        public decimal TotalAmount { get; set; }
        public int QuantityOfDocs { get; set; }
    }
}
