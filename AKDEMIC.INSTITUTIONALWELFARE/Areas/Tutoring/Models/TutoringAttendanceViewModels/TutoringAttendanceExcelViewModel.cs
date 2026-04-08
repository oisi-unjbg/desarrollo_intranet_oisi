// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Tutoring.Models.TutoringAttendanceViewModels
{
    public class TutoringAttendanceExcelViewModel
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
        public List<StudentAttendance> Result { get; set; }

        public TutoringAttendanceExcelViewModel()
        {
            Result = new List<StudentAttendance> { };
        }
    }

    public class StudentAttendance
    {
        public string NameStudent { get; set; }
        public string Dni { get; set; }
        public string UserName { get; set; }
        public string Career { get; set; }
        public int CurrentAcademicYear { get; set; }
        public string Datetime { get; set; }
    }
}
