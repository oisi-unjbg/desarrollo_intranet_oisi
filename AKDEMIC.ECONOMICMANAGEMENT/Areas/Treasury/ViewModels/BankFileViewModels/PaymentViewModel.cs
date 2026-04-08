using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.BankFileViewModels
{
    public class PaymentViewModel
    {
        public string Account { get; set; }

        public Guid ConceptId { get; set; }

        public string Code { get; set; }

        public string Description { get; set; }

        public string UserId { get; set; }

        public string UserCode { get; set; }

        public string User { get; set; }

        public string Type { get; set; }

        public decimal TotalAmount { get; set; }

        public string Date { get; set; }
    }
}
