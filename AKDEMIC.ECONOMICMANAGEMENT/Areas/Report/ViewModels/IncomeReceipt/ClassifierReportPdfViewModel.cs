// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using AKDEMIC.REPOSITORY.Repositories.EconomicManagement.Templates.Payment;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.ViewModels.IncomeReceipt
{
    public class ClassifierReportPdfViewModel
    {
        public string Logo { get; set; }

        public string DateRangeText { get; set; }

        public bool IsPublicSector { get; set; }

        public IncomeReceiptTemplate IncomeReceipt { get; set; }
    }
}
