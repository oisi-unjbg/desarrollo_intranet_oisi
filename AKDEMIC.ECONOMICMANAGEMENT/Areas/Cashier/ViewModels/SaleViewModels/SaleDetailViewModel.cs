using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.SaleViewModels
{
    public class SaleDetailViewModel
    {
        public short Id { get; set; }

        public Guid? DbId { get; set; }

        public Guid ProductId { get; set; }

        public string Name { get; set; }

        public float Quantity { get; set; }

        public decimal Discount { get; set; } = 0M;

        public string Commentary { get; set; } = "";

        public Guid PresentationId { get; set; }

        public string PresentationName { get; set; }

        public decimal UnitaryPrice { get; set; }

        public decimal TotalAmount { get; set; }

        public string Indicator { get; set; }

        public byte toDo { get; set; }
    }
}
