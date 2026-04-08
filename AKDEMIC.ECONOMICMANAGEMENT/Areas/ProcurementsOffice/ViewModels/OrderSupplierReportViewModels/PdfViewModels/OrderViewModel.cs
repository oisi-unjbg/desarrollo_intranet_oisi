using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.ProcurementsOffice.ViewModels.OrderSupplierReportViewModels.PdfViewModels
{
    public class OrderViewModel
    {
        public Guid Id { get; set; }

        public decimal Cost { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime StartDate { get; set; } = DateTime.Now;
        public string Description { get; set; }
        public string FileName { get; set; }
        public string Path { get; set; }
        public long Size { get; set; }
        public int Status { get; set; } = 1;
        public string Title { get; set; }

        public string ParsedEndDate { get; set; }
        public string ParsedStartDate { get; set; }
    }
}
