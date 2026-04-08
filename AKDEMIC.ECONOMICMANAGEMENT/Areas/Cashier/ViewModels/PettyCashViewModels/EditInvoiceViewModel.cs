using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PettyCashViewModels
{
    public class EditInvoiceViewModel
    {
        public Guid InvoiceId { get; set; }

        public string SaleType { get; set; }

        public string ClientName { get; set; }

        public string Invoice { get; set; }

        public string Date { get; set; }

        public string Comment { get; set; }

        public decimal Subtotal { get; set; }

        public decimal Igv { get; set; }

        public decimal Total { get; set; }

        public List<InvoiceDetailViewModel> Details { get; set; }
    }

    public class InvoiceDetailViewModel
    {
        public Guid PaymentId { get; set; }

        public Guid ConceptId { get; set; }

        public string Concept { get; set; }

        public string CurrentAccount { get; set; }

        public decimal Quantity { get; set; }

        public decimal Amount { get; set; }
    }
}
