// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.DisabilityViewModels
{
    public class DisabilityViewModel
    {
        public Guid Id { get; set; }

        public string Code { get; set; }

        public string Name { get; set; }
    }

    public class DisabilityExcelViewModel
    {

        public string Code { get; set; }

        public string Name { get; set; }
    }
}
