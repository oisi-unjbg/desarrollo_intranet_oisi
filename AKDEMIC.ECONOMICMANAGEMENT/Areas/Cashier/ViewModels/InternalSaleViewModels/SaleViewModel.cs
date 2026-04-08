using AKDEMIC.ECONOMICMANAGEMENT.Helpers;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.InternalSaleViewModels
{
    public class SaleViewModel
    {
        public Guid SaleId { get; set; }

        public string UserId { get; set; }

        public Guid ExternalUserId { get; set; }

        public Guid? DependencyId { get; set; }

        public string Date { get; set; }

        public string Details { get; set; }

        public string Voucher { get; set; }

        public string Comment { get; set; }

        public byte PaymentType { get; set; } = CORE.Helpers.ConstantHelpers.Treasury.Invoice.PaymentType.CASH;

        public ICollection<PaymentViewModel> Payments { get; set; }

        public ICollection<SelectListItem> Accounts { get; set; }

        public byte UserType { get; set; } = 1;

        public string VoucherDate { get; set; }

        public decimal VoucherAmount { get; set; }

        public int DocumentType { get; set; }

        public bool AllowDependencySelection { get; set; }
    }
}
