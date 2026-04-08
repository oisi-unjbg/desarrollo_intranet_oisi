using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PaymentViewModel;
using System;
using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PostulantPaymentViewModels
{
    public class PostPostulantViewModel
    {
        public Guid Id { get; set; }

        public Guid PostulantId { get; set; }

        public byte PaymentType { get; set; }

        public List<VoucherViewModel> Vouchers { get; set; }
    }
}
