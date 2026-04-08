using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.ViewModels.BankPayment
{
    public class BankPaymentViewModel
    {
        public string Date { get; set; }
        public string Account { get; set; }
        public string TotalTransaction { get; set; }
        public string TotalAmount { get; set; }
        public List<Detail> Details { get; set; }
    }

    public class Detail
    {
        public string Code { get; set; }
        public string Description { get; set; }
        public string Transaction { get; set; }
        public string Amount { get; set; }
    }
}
