using System;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Models.SupplyOrder
{
    public class SupplyOrderDetailViewModel
    {
        public Guid Id { get; set; }
        public Guid SupplyOrderId { get; set; }
        public string SupplyName { get; set; }
        public Guid ProviderSupplyId { get; set; }
        public decimal Quantity { get; set; }
    }
}
