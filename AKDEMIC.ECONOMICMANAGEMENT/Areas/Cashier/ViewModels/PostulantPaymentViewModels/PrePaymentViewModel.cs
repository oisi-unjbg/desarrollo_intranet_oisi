using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PostulantPaymentViewModels
{
    public class PrePaymentViewModel
    {
        public Guid SaleId { get; set; }

        public string UserId { get; set; }

        public Guid ApplicationTermId { get; set; }
        public Guid AdmisionTypeId { get; set; }
        public byte SchoolType { get; set; }
        public PrePaymentClientViewModel Client { get; set; }

        public string Date { get; set; }

        public string Details { get; set; }

        public string Voucher { get; set; }

        public string Comment { get; set; }
        public string Address { get; set; }
        public byte PaymentType { get; set; } = CORE.Helpers.ConstantHelpers.Treasury.Invoice.PaymentType.CASH;
        public byte UserType { get; set; } = 1;

        public string VoucherDate { get; set; }

        public decimal VoucherAmount { get; set; }
        public ICollection<PrePaymentItemViewModel> Payments { get; set; }

        public ICollection<SelectListItem> Accounts { get; set; }
    }

    public class PrePaymentItemViewModel
    {
        public short Id { get; set; }

        public Guid ProductId { get; set; }

        public string Name { get; set; }

        public decimal Quantity { get; set; }

        public decimal UnitaryPrice { get; set; }

        public string Indicator { get; set; }
        public Guid Account { get; set; }

        public Guid? PaymentId { get; set; }
    }

    public class PrePaymentClientViewModel
    {
        public byte DocumentType { get; set; }
        public string Document { get; set; }
        public string Name { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
    }
}
