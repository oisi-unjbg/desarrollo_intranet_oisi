// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.


using System;
using System.Collections.Generic;

namespace AKDEMIC.INTRANET.Areas.AcademicRecord.Models.Request
{
    public class AcademicRecordDegreeViewModel
    {
        public string UniversityLogo { get; set; }
        public string RecordCode { get; set; }
        public AcademicRecordDegreeStudentViewModel Student { get; set; }
        public List<AcademicRecordDegreeTermViewModel> Terms { get; set; }
    }

    public class AcademicRecordDegreeStudentViewModel
    {
        public string FullName { get; set; }
        public string Faculty { get; set; }
        public string Career { get; set; }
        public string UserName { get; set; }
    }

    public class AcademicRecordDegreeTermViewModel
    {
        public string Name { get; set; }
        public List<AcademicRecordDegreeCourseViewModel> Courses { get; set; }
    }

    public class AcademicRecordDegreeCourseViewModel
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public DateTime? Date { get; set; }
        public List<int> Grades { get; set; }
    }
}
