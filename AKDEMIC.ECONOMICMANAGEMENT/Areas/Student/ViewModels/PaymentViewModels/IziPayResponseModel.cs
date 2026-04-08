// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Student.ViewModels.PaymentViewModels
{
    public class IziPayResponseModel
    {
        public string ShopId { get; set; }
        public string OrderStatus { get; set; }
        public DateTime ServerDate { get; set; }

        public IziPayOrderDetails OrderDetails { get; set; }
        public List<IziPayTransactionModel> Transactions { get; set; }
    }

    public class IziPayOrderDetails
    {
        public string OrderCurrency { get; set; }
        public int OrderTotalAmount { get; set; }
        public string OrderId { get; set; }
    }

    public class IziPayTransactionModel
    {
        public string ShopId { get; set; }
        public string Uuid { get; set; }
        public string DetailedStatus { get; set; }
        public string ErrorCode { get; set; }
        public string ErrorMessage { get; set; }

        public IziPayTransactionDetailsModel TransactionDetails { get; set; }
    }
    public class IziPayTransactionDetailsModel
    {
        public int EffectiveAmount { get; set; }
        public string EffectiveCurrency { get; set; }

        public IziPayCardDetails CardDetails { get; set; }
    }

    public class IziPayCardDetails
    {
        public string EffectiveBrand { get; set; }
        public string Pan { get; set; }
    }
}
