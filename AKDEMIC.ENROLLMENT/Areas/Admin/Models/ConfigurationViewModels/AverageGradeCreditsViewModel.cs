// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.ConfigurationViewModels
{
    public class AverageGradeCreditsViewModel
    {
        public Guid Id { get; set; }

        public decimal Credits { get; set; }

        public decimal Start { get; set; }

        public decimal End { get; set; }

        public string Name { get; set; }

        public bool GreaterThan { get; set; }

        public bool LessThan { get; set; }
    }
}
