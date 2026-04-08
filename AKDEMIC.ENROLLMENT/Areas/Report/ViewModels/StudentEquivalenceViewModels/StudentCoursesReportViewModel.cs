// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.StudentEquivalenceViewModels
{
    public class StudentCoursesReportViewModel
    {
        public string Faculty { get; set; }
        public string Career { get; set; }
        public string EnrollmentSituation { get; set; }
        public string Date { get; set; }
        public string Curriculum { get; set; }
        public string Term { get; set; }
        public string EquivalenceResolution { get; set; }
        public string UserName { get; set; }
        public string FullName { get; set; }

        public List<CourseEquivalenceViewModel> Courses { get; set; }
    }

    public class CourseEquivalenceViewModel
    {
        public int Number { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public int Grade { get; set; }
        public string Type { get; set; }
        public string OldCourseCode { get; set; }
        public string OldCourseName { get; set; }
        public string Date { get; set; }
    }
}
