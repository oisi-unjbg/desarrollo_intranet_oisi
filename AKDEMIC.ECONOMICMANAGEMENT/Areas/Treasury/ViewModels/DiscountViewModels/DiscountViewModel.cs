// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.DiscountViewModels
{
    public class DiscountViewModel
    {
        public string UserId { get; set; }

        public byte DiscountType { get; set; }

        public decimal Discount { get; set; }

        public Guid PaymentId { get; set; }
    }
}
