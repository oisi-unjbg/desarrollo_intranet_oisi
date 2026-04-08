using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.SaleViewModels
{
    public class SaleViewModel
    {
        [Required]
        public Guid ClientId { get; set; }

        [Required]
        public byte DocumentType { get; set; }

        [Required]
        public string Details { get; set; }

        public string Comment { get; set; }

        [Required]
        public byte PaymentType { get; set; } = CORE.Helpers.ConstantHelpers.Treasury.Invoice.PaymentType.CASH;

        public string Voucher { get; set; }

        public string VoucherDate { get; set; }

        public decimal VoucherAmount { get; set; }
    }
}
