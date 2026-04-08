using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.BankFileViewModels
{
    public class ProcessPaymentViewModel
    {
        public Guid ConceptId { get; set; }

        public string UserId { get; set; }

        public string Date { get; set; }
    }
}
