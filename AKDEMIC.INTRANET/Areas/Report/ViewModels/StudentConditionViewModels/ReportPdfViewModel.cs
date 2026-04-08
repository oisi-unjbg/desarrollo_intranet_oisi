// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;

namespace AKDEMIC.INTRANET.Areas.Report.ViewModels.StudentConditionViewModels
{
    public class ReportPdfViewModel
    {
        public string Logo { get; set; }
        public string Term { get; set; }
        public List<StudentConditionViewModel> Students { get; set; }
    }
}
