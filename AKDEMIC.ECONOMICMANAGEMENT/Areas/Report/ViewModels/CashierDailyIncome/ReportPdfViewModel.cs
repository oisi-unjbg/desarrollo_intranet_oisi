// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.ViewModels.CashierDailyIncome
{
    public class ReportPdfViewModel
    {
        public string Logo { get; set; }
        public string Date { get; set; }
        public string Cashier { get; set; }
        public string Series { get; set; }

        public List<ReportPdfDetailViewModel> Details { get; set; }
    }

    public class ReportPdfDetailViewModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal Amount { get; set; }
        public decimal PrevAmount { get; set; }
        public decimal Total { get; set; }
    }
}
