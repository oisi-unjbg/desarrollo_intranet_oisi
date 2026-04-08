using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PaymentViewModel;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PostulantPaymentViewModels
{
    public class InvoiceViewModel
    {
        public Guid Id { get; set; }

        public bool HasPartialPayment { get; set; }

        public bool IsPartialPayment { get; set; }

        public string Dni { get; set; }

        public string FullName { get; set; }

        public string Date { get; set; }

        public string Number { get; set; }

        public bool Canceled { get; set; }

        public byte PaymentType { get; set; }

        public decimal TotalAmountRequired { get; set; }

        public decimal Subtotal { get; set; }

        public decimal IgvAmount { get; set; }

        public decimal Descount { get; set; }

        public decimal Total { get; set; }

        public string Voucher { get; set; }

        public string Comment { get; set; }

        public Guid PostulantId { get; set; }

        public List<InvoiceDetailViewModel> InvoiceDetails { get; set; }

        public List<SelectListItem> CurrentAccounts { get; set; }
    }
}
