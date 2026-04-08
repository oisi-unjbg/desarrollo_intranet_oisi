using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.ReportPaymentViewModels
{

    public class ReportViewModel
    {
        public List<ReportByAccountViewModel> reportByAccounts { get; set; }
        public string Account { get; set; }
        public decimal TotalGeneral { get; set; }
        public string Date { get; set; }
        public int Pages { get; set; }
    }

    public class ReportByAccountViewModel
    {
        public List<PaymentViewModel> Payments { get; set; }
        public string Account { get; set; }
        public decimal Total { get; set; }

    }
    public class PaymentViewModel
    {
        public string UserId { get; set; }
        public string Receipt { get; set; }
        public string Date { get; set; }
        public string Account { get; set; }
        public string Faculty { get; set; }
        public string Student { get; set; }
        public decimal Amount { get; set; }
    }
}
