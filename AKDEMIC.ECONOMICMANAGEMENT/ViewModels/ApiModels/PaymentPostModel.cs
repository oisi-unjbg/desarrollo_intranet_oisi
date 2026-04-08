// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.ViewModels.ApiModels
{
    public class PaymentPostModel
    {
        public string Description { get; set; }
        public int Type { get; set; }
        public DateTime Date { get; set; }
        public Guid EntityId { get; set; }
        public Guid ConceptId { get; set; }
        public decimal SubTotal { get; set; }
        public decimal IgvAmount { get; set; }
        public decimal Total { get; set; }
        public decimal Quantity { get; set; }
        public string OperationCodeB { get; set; }
        public string BankAgentCode { get; set; }
        public string BankCashierCode { get; set; }
        public string BankCondition { get; set; }
        public Guid EntityLoadFormatId { get; set; }
        public string UserName { get; set; }
        public string CurrentAccount { get; set; }
    }
}
