using System;
using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PostulantPaymentViewModels
{
    public class PostulantInvoiceViewModel : PaymentViewModel.InvoiceViewModel
    {
        public Guid PostulantId { get; set; }

        public List<Guid> Payments { get; set; } = new List<Guid>();
    }
}
