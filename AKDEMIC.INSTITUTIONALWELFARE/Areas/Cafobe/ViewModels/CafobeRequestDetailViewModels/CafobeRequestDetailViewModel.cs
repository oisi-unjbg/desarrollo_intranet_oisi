// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.AspNetCore.Http;
using System;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.ViewModels.CafobeRequestDetailViewModels
{
    public class CafobeRequestDetailViewModel
    {
        public Guid CafobeRequestId { get; set; }
        public int Status { get; set; }
        public string Comentary { get; set; }
    }
}
