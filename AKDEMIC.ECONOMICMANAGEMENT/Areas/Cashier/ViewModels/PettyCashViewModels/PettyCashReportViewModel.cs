using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PettyCashViewModels
{
    public class PettyCashReportViewModel
    {
        public string Year { get; set; }
        public string Month { get; set; }
        public string Day { get; set; }
        public string Total { get; set; }
        public string NormalizedDate { get; set; }
        public string CollectorUser { get; set; }
        public string CollectorName { get; set; }
        public List<PettyCashReportDetailViewModel> Details { get; set; }
        public List<PettyCashReportCurrentAccountViewModel> Accounts { get; set; }
    }

    public class PettyCashReportCurrentAccountViewModel
    {
        public string CurrentAccount { get; set; }
        public string Total { get; set; }
    }

    public class PettyCashReportDetailViewModel
    {
        public bool InvoiceAnnulled { get; set; }
        public string Number { get; set; }
        public string Date { get; set; }
        public string Concept { get; set; }
        public string Amount { get; set; }
        public string Account { get; set; }
        public string CurrentAccount { get; set; }
        public string ClientName { get; set; }
        public string BroadCastDate { get; set; }
        public byte InvoicePaymentType { get; set; }
    }
}
