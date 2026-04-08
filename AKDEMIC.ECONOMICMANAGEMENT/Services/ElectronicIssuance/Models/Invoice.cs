using System;
using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Services.ElectronicIssuance.Models
{
    public class Invoice
    {
        public Customer Customer { get; set; }
        public DateTime UtcIssueDate { get; set; }
        public string Serie { get; set; }
        public int Number { get; set; }
        public IEnumerable<InvoiceDetail> Details { get; set; }
    }
}
