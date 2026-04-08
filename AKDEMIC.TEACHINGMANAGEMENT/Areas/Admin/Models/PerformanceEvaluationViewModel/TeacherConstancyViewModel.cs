// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.PerformanceEvaluationViewModel
{
    public class TeacherConstancyViewModel
    {
        public string HeaderText { get; set; }
        public string SubHeaderText { get; set; }
        public string Image { get; set; }
        public string UserCode { get; set; }
        public string Evaluation { get; set; }
        public string UserFullName { get; set; }
        public bool PercentageRaitingScale { get; set; }
        public string Term { get; set; }
        public decimal FinalGrade { get; set; }
        public List<TeacherSectionConstancyViewModel> TeacherSections { get; set; }
        public List<ConstancyRubricViewModel> Rubrics { get; set; }
    }

    public class TeacherSectionConstancyViewModel
    {
        public int AcademicYear { get; set; }
        public string Section { get; set; }
        public string Faculty { get; set; }
        public string Career { get; set; }
        public string CourseCode { get; set; }
        public string Course { get; set; }
        public decimal TotalFinalGrade { get; set; }
        public int Surveyed { get; set; }
        public decimal Score { get; set; }
        public decimal Average { get; set; }
    }

    public class ConstancyRubricViewModel
    {
        public decimal Min { get; set; }
        public decimal Max { get; set; }
        public string Description { get; set; }
    }
}
