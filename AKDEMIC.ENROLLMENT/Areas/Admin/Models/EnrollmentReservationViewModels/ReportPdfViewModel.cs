// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentReservationViewModels
{
    public class ReportPdfViewModel
    {
        public string Faculty { get; set; }
        public string Career { get; set; }
        public string Term { get; set; }

        public string Logo { get; set; }
        public string SuperiorText { get; set; }
        public string HeaderText { get; set; }
        public string SubheaderText { get; set; }

        public List<ReportPdfDetailViewModel> Students { get; set; }
    }
}
