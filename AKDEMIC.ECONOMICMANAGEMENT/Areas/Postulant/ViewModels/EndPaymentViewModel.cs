using DocumentFormat.OpenXml.Office2010.ExcelAc;
using System;
using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Postulant.ViewModels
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

    public class ErrorPaymentViewModel
    {
        public string EciCode { get; set; }
        public string EciDescription { get; set; }
        public string ActionDescription { get; set; }
        public int NumberOfOperation { get; set; }
        public string Brand { get; set; }
        public string Card { get; set; }
        public decimal TotalAmount { get; set; }
        public string ProductDescription { get; set; }
        public string TraceNumber { get; set; }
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
