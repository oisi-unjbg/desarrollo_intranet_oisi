using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.ProcurementsOffice.ViewModels.OrderSupplierReportViewModels
{
    public class OrderSupplierReportViewModel
    {
        public SupplierViewModel SupplierViewModel { get; set; }

        public int Total { get; set; }
        public Dictionary<string, string> OrderStatusValues { get; set; }
    }
}
