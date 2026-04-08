// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.AcademicDepartmentViewModels
{
    public class ReportPDFViewModel
    {
        public string Img { get; set; }
        public List<ReportDetailViewModel> Details { get; set; }
    }

    public class ReportDetailViewModel
    {
        public string Faculty { get; set; }
        public string AcadedmicDepartment { get; set; }
        public string Coordinator { get; set; }
        public string Director { get; set; }
        public string Secretary { get; set; }
    }
}
