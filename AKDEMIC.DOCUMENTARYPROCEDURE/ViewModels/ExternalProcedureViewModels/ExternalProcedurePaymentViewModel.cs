using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.ExternalProcedureViewModels
{
    public class ExternalProcedurePaymentViewModel
    {
        public Guid UserExternalProcedureId { get; set; }
        public decimal Total { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Igv { get; set; }
        public string Description { get; set; }
        public string Status { get; set; }
        public bool IsPending { get; set; }
        public string PaymentDate { get; set; }
        public string Name { get; set; }
        public string PaternalSurName { get; set; }
        public string MaternalSurName { get; set; }
        public string Email { get; set; }
        public string DocumentType { get; set; }
        public string DocumentNumber { get; set; }
        public VisaPaymentFormViewModel VisaFormData { get; set; }
    }

    public class VisaPaymentFormViewModel
    {
        public string ScriptBase { get; set; }
        public string SessionToken { get; set; }
        public string MerchantId { get; set; }
        public int PurchaseNumber { get; set; }
        public decimal Amount { get; set; }
        public int ExpirationMinutes { get; set; }
    }
}
