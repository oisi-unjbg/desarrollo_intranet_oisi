// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Student.ViewModels.IziPayViewModels
{
    public class CreatePaymentRequestModel
    {
        public int Amount { get; set; }
        public string Currency { get; set; }
        public string OrderId { get; set; }
        public CustomerRequestModel Customer { get; set; }
    }

    public class CustomerRequestModel
    {
        public string Email { get; set; }
    }

    public class CreatePaymentResponseModel
    {
        public string Status { get; set; }
        public AnswerResponseModel Answer { get; set; }
    }
    public class AnswerResponseModel
    {
        public string FormToken { get; set; }
    }
}
