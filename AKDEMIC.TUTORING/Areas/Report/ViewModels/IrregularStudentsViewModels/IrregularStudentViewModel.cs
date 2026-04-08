// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.TUTORING.Areas.Report.ViewModels.IrregularStudentsViewModels
{
    public class IrregularStudentViewModel
    {
        public string Day { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
        public string Term { get; set; }
        public string Logo { get; set; }
        public string JsPath { get; set; }
        public string Time { get; set; }
        public string Career { get; set; }
        public string AcademicYear { get; set; }
        public DateTime Today { get; set; }
        public List<StudentViewModel> Result { get; set; }

        public IrregularStudentViewModel()
        {
            Result = new List<StudentViewModel> { };
        }
    }

    public class StudentViewModel
    {
        public Guid Id { get; set; }
        public string Username { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string CurriculumCode { get; set; }
        public string SecttionCode { get; set; }
        public string Course { get; set; }
        public string Career { get; set; }
        public string AcademicProgram { get; set; }
        public string Try { get; set; }
        public string CurrentAcademicYear { get; set; }
        public string Faculty { get; set; }
        public string Sex { get; set; }
        public string Dni { get; set; }

    }
}
