// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.ViewModels.ReportCafobeRequestViewModels
{
    public class CafobeRequestViewModel
    {
        public string FullName { get; set; }

        public string UserName { get; set; }

        public string FacultyName { get; set; }

        public string TypeText { get; set; }

        public string TermName { get; set; }

        public DateTime ActualDate { get; set; }

        public string Observation { get; set; }

        public string SexText { get; set; }
    }
}
