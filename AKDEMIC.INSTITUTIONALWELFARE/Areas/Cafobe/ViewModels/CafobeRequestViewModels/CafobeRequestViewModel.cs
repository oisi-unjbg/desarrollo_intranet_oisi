// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.ViewModels.CafobeRequestViewModels
{
    public class CafobeRequestViewModel
    {
        public Guid CafobeRequestId { get; set; }
        public int Status { get; set; }
        public string Observation { get; set; }
        public IFormFile ApprovedResolutionFile { get; set; }
        public decimal SupportAmount { get; set; }
    }
}
