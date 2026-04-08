using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PettyCashBookViewModels
{
    public class ReportDetailViewModel
    {
        public DateTime DateTime { get; set; }

        public string Date { get; set; }

        public string Number { get; set; }

        public string Description { get; set; }

        public string Invoice { get; set; }

        public byte? InvoicePaymentType { get; set; }

        public bool InvoiceAnnulled { get; set; }

        public string Income { get; set; }

        public string Expense { get; set; }

        public string Account { get; set; }
    }
}
