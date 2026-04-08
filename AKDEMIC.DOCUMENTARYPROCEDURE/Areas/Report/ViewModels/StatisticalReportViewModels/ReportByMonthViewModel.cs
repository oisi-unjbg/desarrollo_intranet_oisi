// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Report.ViewModels.StatisticalReportViewModels
{
    public class ReportByMonthViewModel
    {
        public int Month { get; set; }

        //TUPA
        public int TupaFinished{ get; set; }
        public int TupaInProgress { get; set; }

        public int ProcedureFinished { get; set; }
        public int ProcedureInProgress { get; set; }
    }
}
