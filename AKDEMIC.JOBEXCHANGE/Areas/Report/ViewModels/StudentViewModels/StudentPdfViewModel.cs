// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.Areas.Report.ViewModels.StudentViewModels
{
    public class StudentPdfViewModel
    {
        public string Logo { get; set; }
        public List<StudentInformationViewModel> Students { get; set; }
    }

    public class StudentInformationViewModel
    {
        public string UserName { get; set; }
        public string FullName { get; set; }
        public string Dni { get; set; }
        public string CareerName { get; set; }
        public string AdmissionTermName { get; set; }
        public string AdmissionTypeName { get; set; }
    }
}
