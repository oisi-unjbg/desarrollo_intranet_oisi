// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Student.ViewModels.PaymentViewModels
{
    public class SuccessViewModel
    {
        public decimal Total { get; set; }
        public string CreditCard { get; set; }
        public string Date { get; set; }
        public string Time { get; set; }
        public string TransactionId { get; set; }
        public string FileLink { get; set; }
    }
}
