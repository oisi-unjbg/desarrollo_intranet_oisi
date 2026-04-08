using System;
using System.Collections.Generic;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Models.PurchaseOrder
{
    public class PurchaseOrderViewModel
    {
        public Guid Id { get; set; }
        public Guid ProviderId { get; set; }
        public DateTime? AcceptanceDate { get; set; }
        public int Number { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public List<PurchaseOrderDetailViewModel> PurchaseOrderDetails { get; set; }
    }

}
