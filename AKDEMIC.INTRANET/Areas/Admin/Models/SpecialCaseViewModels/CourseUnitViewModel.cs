// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.INTRANET.Areas.Admin.Models.SpecialCaseViewModels
{
    public class CourseUnitViewModel
    {
        public Guid? Id { get; set; }
        public Guid CourseSyllabusId { get; set; }
        public string Name { get; set; }
        public int WeekStart { get; set; }
        public int WeekEnd { get; set; }
        public bool EquivalentUnits { get; set; }
        public int AcademicProgressPercentage { get; set; }
    }
}
