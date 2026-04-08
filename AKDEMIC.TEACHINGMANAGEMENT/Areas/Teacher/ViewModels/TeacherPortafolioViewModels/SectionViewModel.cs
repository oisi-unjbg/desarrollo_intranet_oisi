// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.ViewModels.TeacherPortafolioViewModels
{
    public class SectionViewModel
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public Guid TermId { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public string Code { get; set; }
        public string TeacherId { get; set; }
        public string Term { get; set; }
        public List<CourseUnitViewModel> CourseUnits { get; set; }
    }
}
