// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Student.ViewModels.PaymentViewModels
{
    public class PaymentRequestDetailViewModel
    {
        public string Description { get; set; }
        public decimal Igv { get; set; }
        public decimal SubTotal { get; set; }
        public decimal Total { get; set; }
    }
}
