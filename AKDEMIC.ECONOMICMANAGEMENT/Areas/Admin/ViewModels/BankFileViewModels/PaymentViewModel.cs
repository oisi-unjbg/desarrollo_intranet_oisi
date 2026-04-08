using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.BankFileViewModels
{
    public class PaymentViewModel
    {
        public string CurrentAccount { get; set; }

        public Guid ConceptId { get; set; }
        public Guid CurrentId { get; set; }
        public Guid? ClientId { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public string UserId { get; set; }

        public string UserCode { get; set; }

        public string User { get; set; }

        public string Type { get; set; }

        public decimal Amount { get; set; }

        public string Date { get; set; }
        public string Time { get; set; }

        public string SecuenceCode { get; set; }
        public string BankCashierCode { get; set; }
        public string BankAgentCode { get; set; }
        public string BankCondition { get; set; }
    }
}
