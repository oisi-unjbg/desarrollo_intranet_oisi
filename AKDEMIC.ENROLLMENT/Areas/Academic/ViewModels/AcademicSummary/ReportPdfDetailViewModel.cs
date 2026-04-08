// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Academic.ViewModels.AcademicSummary
{
    public class ReportPdfDetailViewModel
    {
        public string Code { get; set; }

        public string FullName { get; set; }

        public string Career { get; set; }

        public string Faculty { get; set; }

        public int AcademicYear { get; set; }

        public decimal TotalCredits { get; set; }

        public decimal ApprovedCredits { get; set; }
    }
}
