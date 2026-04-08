using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.ProcurementsOffice.ViewModels.OrderSupplierReportViewModels.PdfViewModels
{
    public class SupplierViewModel
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string RUC { get; set; }
    }
}
