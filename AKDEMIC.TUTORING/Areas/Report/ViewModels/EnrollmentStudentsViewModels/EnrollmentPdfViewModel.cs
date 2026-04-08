// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Templates.Student;

namespace AKDEMIC.TUTORING.Areas.Report.ViewModels.EnrollmentStudentsViewModels
{
    public class EnrollmentPdfViewModel
    {
        public string Image { get; set; }
        public string Faculty { get; set; }
        public string AcademicProgram { get; set; }
        public string Career { get; set; }
        public string Term { get; set; }
        public string AcademicYear { get; set; }
        public List<ReportTutoringPDFTemplate> Students { get; set; }
    }
}
