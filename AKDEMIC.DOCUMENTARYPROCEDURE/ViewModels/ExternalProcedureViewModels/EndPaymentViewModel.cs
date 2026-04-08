using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.ExternalProcedureViewModels
{
    public class EndPaymentViewModel
    {
        public string OperationStatus { get; set; }
        public int NumberOfOperation { get; set; }
        public string CreditDebitCardNumber { get; set; }
        public string CustomerName { get; set; }
        public DateTime DateOfPayment { get; set; }
        public decimal TotalAmount { get; set; }
        public string Currency { get; set; }
        public string ProductDescription { get; set; }
        public string ActionDescription { get; set; }
    }

    public class ConfirmationPaymentViewModel
    {
        public List<PaymentDetailViewModel> Payments { get; set; }
        public int PurchaseNumber { get; set; }
    }

    public class PaymentDetailViewModel
    {
        public string Description { get; set; }
        public decimal Igv { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
    }
}
