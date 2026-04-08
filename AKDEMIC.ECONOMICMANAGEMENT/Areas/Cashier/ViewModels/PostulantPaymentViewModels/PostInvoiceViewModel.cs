using System;
using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PostulantPaymentViewModels
{
    public class PostInvoiceViewModel
    {
        public Guid Id { get; set; }

        public Guid PostulantId { get; set; }

        public bool IsPartialPayment { get; set; }

        public decimal TotalAmount { get; set; }

        public byte PaymentType { get; set; } = CORE.Helpers.ConstantHelpers.Treasury.Invoice.PaymentType.CASH;

        public string Voucher { get; set; }

        public string VoucherDate { get; set; }

        public decimal VoucherAmount { get; set; }

        public List<Guid> Payments { get; set; }

        public string Comment { get; set; }

        public List<VoucherViewModel> Vouchers { get; set; }

        public List<InvoiceDetailViewModel> PaymentDetails { get; set; }
    }
}
