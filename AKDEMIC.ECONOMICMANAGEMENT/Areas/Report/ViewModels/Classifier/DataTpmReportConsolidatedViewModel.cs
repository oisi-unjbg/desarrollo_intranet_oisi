// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Report.ViewModels.Classifier
{
    public class DataTpmReportConsolidatedViewModel
    {
        public Guid Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal TotalAmount { get; set; }

        public List<DataTpmReportConsolidatedViewModel> Classifiers { get; set; }
    }
}
