using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.InternalSaleViewModels
{
    public class PaymentViewModel
    {
        //public Guid Id { get; set; }

        //public string Description { get; set; }

        //public decimal Quantity { get; set; }

        //public decimal UnitPrice { get; set; }

        //public Guid ConceptId { get; set; }

        public short Id { get; set; }

        public Guid ProductId { get; set; }

        public string Name { get; set; }

        public decimal Quantity { get; set; }     

        public decimal UnitaryPrice { get; set; }

        public string Indicator { get; set; }
        public Guid Account { get; set; }

        public Guid? PaymentId { get; set; }
    }
}
