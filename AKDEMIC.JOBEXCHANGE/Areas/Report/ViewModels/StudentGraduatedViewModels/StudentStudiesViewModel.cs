// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AKDEMIC.JOBEXCHANGE.Areas.Report.ViewModels.StudentGraduatedViewModels
{
    public class StudentStudiesViewModel
    {
        public string UserName { get; set; }
        public string DNI { get; set; }
        public string FullName { get; set; }
        public string CareerName { get; set; }
        public string WeightedAverageGrade { get; set; }
        public string UserPicture { get; set; }
        public string StudentState { get; set; }
        public string Email { get; set; }
        public string DegreeYear { get; set; }

        public StudyViewModel BachelorDegree { get; set; }
        public StudyViewModel ProfesionalTitleDegree { get; set; }
    }

    public class StudyViewModel
    {
        public string Year { get; set; }
        public string Resolution { get; set; }
        public string ResolutionDate { get; set; }
        public string Diploma { get; set; }
        public string DiplomaDate { get; set; }
    }

}
