// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.ViewModels.TeacherPortafolioViewModels
{
    public class AcademicYearViewModel
    {
        public int Number { get; set; }
        public List<AcademicYearCourseViewModel> Courses { get; set; }
    }

    public class AcademicYearCourseViewModel
    {
        public Guid Id { get; set; }
        public Guid CourseId { get; set; }
        public string Course { get; set; }
        public bool IsElective { get; set; }
        public List<PreRequisiteViewModel> PreRequisites { get; set; }
    }

    public class PreRequisiteViewModel
    {
        public Guid Id { get; set; }
        public string Course { get; set; }
    }
}
