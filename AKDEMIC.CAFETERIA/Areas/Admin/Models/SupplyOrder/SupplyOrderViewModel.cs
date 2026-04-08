using System;
using System.Collections.Generic;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Models.SupplyOrder
{
    public class SupplyOrderViewModel
    {
        public Guid Id { get; set; }
        public Guid PurchaseOrderId{ get; set; }
        public Guid ProviderId { get; set; }
        public List<SupplyOrderDetailViewModel> SupplyOrderDetailsBreakfast { get; set; }
        public List<SupplyOrderDetailViewModel> SupplyOrderDetailsLunch { get; set; }
        public List<SupplyOrderDetailViewModel> SupplyOrderDetailsDinner { get; set; }
    }
}
