// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Student.Models.ExoneratedCourseEnrollmentViewModels
{
    public class ProformaViewModel
    {
        public string TitleText { get; set; }
        public string FooterText { get; set; }

        public string StudentCode { get; set; }
        public string StudentName { get; set; }
        public string SchoolName { get; set; }
        public string Semester { get; set; }
        public string PrintingDate { get; set; }
        public string InstitutionLogo { get; set; }

        public List<ProformaCourseViewModel> Courses { get; set; }
        public List<ProformaProcedureViewModel> Procedures { get; set; }
    }

    public class ProformaCourseViewModel
    {
        public Guid CourseId { get; set; }
        public int Cicle { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
        public string Section { get; set; }
        public decimal Credits { get; set; }
        public int Times { get; set; } = 1;
    }

    public class ProformaProcedureViewModel
    {
        public string Name { get; set; }
        public decimal Cost { get; set; }
    }
}
