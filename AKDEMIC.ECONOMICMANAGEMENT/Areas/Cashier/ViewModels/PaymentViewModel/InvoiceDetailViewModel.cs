using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PaymentViewModel
{
    public class InvoiceDetailViewModel
    {
        public Guid Id { get; set; }

        public string Description { get; set; }

        public decimal Quantity { get; set; }

        //public decimal UnitPrice { get; set; }

        //public decimal Discount { get; set; }

        //public decimal IgvAmount { get; set; }

        //public decimal SubTotal { get; set; }

        public decimal Total { get; set; }

        public string Classifier { get; set; }

        public string CurrentAccount { get; set; }

        public Guid CurrentAccountId { get; set; }

        public string AccountingPlan { get; set; }

        public bool IsTaxed { get; set; }

        public bool IsFixedAmount { get; set; }
    }
}
