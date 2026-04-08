// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Student.ViewModels.PaymentViewModels
{
    public class PaymentRequestViewModel
    {
        public string FormToken { get; set; }
        public decimal Total { get; set; }
        public Guid HeaderId { get; set; }

        public List<PaymentRequestDetailViewModel> Details { get; set; }
    }
}
