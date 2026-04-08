// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.PaymentViewModel
{
    public class PaymentModel
    {
        public Guid Id { get; set; }

        public int Type { get; set; }

        public string ConceptCode { get; set; }

        public string Description { get; set; }

        public decimal Total { get; set; }

        public decimal SubTotal { get; set; }

        public decimal Discount { get; set; }

        public decimal Igv { get; set; }

        public DateTime IssueDate { get; set; }

        public decimal Quantity { get; set; }

        public bool IsTaxed { get; set; }

        public string Username { get; set; }

        public string Term { get; set; }

        public Guid? ConceptId { get; set; }
    }
}
