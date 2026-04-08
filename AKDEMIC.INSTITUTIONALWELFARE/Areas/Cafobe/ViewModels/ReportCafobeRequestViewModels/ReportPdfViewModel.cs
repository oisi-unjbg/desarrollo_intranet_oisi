// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.ViewModels.ReportCafobeRequestViewModels
{
    public class ReportPdfViewModel
    {
        public List<CafobeRequestViewModel> CafobeRequests { get; set; }

        public List<CafobeRequestDetailViewModel> CafobeRequestDetails { get; set; }
        public string Logo { get; set; }
        public string InstitutionName { get; set; }
    }
}
