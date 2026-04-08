using System;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Models.PurchaseOrder
{
    public class PurchaseOrderDetailViewModel
    {
        public Guid Id { get; set; }
        public Guid PurchaseOrderId { get; set; }
        public Guid SupplyId { get; set; }        
        public decimal Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal Amount { get; set; }
    }
}
