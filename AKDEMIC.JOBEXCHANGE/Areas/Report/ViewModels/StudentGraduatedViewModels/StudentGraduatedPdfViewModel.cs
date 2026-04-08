// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using DocumentFormat.OpenXml.Office2010.ExcelAc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Report.ViewModels.StudentGraduatedViewModels
{
    public class StudentGraduatedPdfViewModel
    {
        public string Logo { get; set; }
        public List<StudentGraduatedInformationViewModel> Students { get; set; }
    }

    public class StudentGraduatedInformationViewModel
    {
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Dni { get; set; }
        public string CareerName { get; set; }
        public string StudentState { get; set; }
        public string GraduationTermName { get; set; }
    }
}
