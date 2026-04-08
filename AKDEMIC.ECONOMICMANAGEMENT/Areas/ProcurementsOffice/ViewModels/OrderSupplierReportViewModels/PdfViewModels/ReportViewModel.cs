using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.ProcurementsOffice.ViewModels.OrderSupplierReportViewModels.PdfViewModels
{
    public class ReportViewModel
    {
        public SupplierViewModel SupplierViewModel { get; set; }
        public List<OrderViewModel> OrderViewModels { get; set; }
    }
}
