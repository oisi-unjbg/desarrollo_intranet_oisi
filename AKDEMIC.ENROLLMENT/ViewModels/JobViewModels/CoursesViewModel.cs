// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.ViewModels.JobViewModels
{
    public class CoursesViewModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string CareerCode { get; set; }
        public decimal Credits { get; set; }
        public byte AcademicYear { get; set; }
        public string CurriculumCode { get; set; }
        public bool IsElective { get; set; }
    }
}
