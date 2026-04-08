// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.INTRANET.Areas.Teacher.Models.CourseViewModels
{
    public class CourseUnitViewModel
    {
        public Guid? Id { get; set; }
        public Guid CourseSylabusId { get; set; }
        public string Name { get; set; }

        public int WeekNumberStart { get; set; }

        public int WeekNumberEnd { get; set; }
        public int AcademicProgressPercentage { get; set; }
        public int Number { get; set; }
        public bool EquivalentUnits { get; set; }
        public List<CourseUnitActivityViewModel> Activities { get; set; }
        public List<CourseUnitResourceViewModel> Resources { get; set; }
    }
}
