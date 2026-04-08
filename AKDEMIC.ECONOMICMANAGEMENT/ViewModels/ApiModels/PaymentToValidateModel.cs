// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.ECONOMICMANAGEMENT.ViewModels.ApiModels
{
    public class PaymentToValidateModel
    {
        public string UserName { get; set; }
        public Guid? ConceptId { get; set; }
        public string Code { get; set; }
        public string Description { get; set; }
        public decimal Amount { get; set; }
        public DateTime Date { get; set; }
        public string SecuenceCode { get; set; }
        public string BankCashierCode { get; set; }
        public string BankAgentCode { get; set; }
        public string BankCondition { get; set; }
    }
}
