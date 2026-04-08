using System;
using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PaymentViewModel
{
    public class NewInvoiceViewModel
    {
        public string UserName { get; set; }

        public int Database { get; set; } = 1;

        public List<Guid> Payments { get; set; } = new List<Guid>();
    }
}
