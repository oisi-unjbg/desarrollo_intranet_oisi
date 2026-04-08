// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CurriculumViewModels
{
    public class AcademicYearCreditViewModel
    {
        public byte AcademicYear { get; set; }

        public decimal StartCredits { get; set; }

        public decimal EndCredits { get; set; }

        public decimal Credits { get; set; }
    }
}
