// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.ViewModels.CafobeRequestViewModels;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.ViewModels.ReportCafobeRequestViewModels
{
    public class ReportConstancyPdfViewModel
    {
        public CafobeRequestViewModel CafobeRequest { get; set; }
        public string Term { get; set; }
        public string Career { get; set; }
        public string Faculty { get; set; }
        public string Logo { get; set; }
        public string InstitutionName { get; set; }
    }
}
