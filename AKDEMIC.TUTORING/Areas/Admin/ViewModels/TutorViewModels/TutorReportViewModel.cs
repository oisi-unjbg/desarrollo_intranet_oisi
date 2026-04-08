// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutorViewModels
{
    public class TutorReportViewModel
    {
        #region ConstanciaTemplate
        public string ImgLogoUrl { get; set; }
        public string UniversityAddress { get; set; }
        public string UniversityMainCampus { get; set; }
        public string UniversityEmail { get; set; }
        #endregion

        public string ConstancyNumber { get; set; }
        public string TutorFullName { get; set; }
        public string FacultyName { get; set; }
        public string CareerName { get; set; }
        public string SemesterText { get; set; }
        public string TermName { get; set; }
        public string TutorCharge { get; set; }

    }
}
