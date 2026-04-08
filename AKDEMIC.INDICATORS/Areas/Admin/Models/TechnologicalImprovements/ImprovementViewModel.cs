// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.INDICATORS.Areas.Admin.Models.TechnologicalImprovements
{
    public class ImprovementViewModel
    {
        public Guid? Id { get; set; }
        public int Year { get; set; }
        public int Number { get; set; }
        public Guid IndicatorProcessesId { get; set; }
    }
}
