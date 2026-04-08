// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.Areas.Report.ViewModels.SectionClassScheduleViewModels
{
    public class ReportPDFViewModel
    {
        public string Image { get; set; }
        public string Term { get; set; }
        public string Career { get; set; }
        public string Curriculum { get; set; }
        public string Course { get; set; }
        public string Section { get; set; }
        public List<(TimeSpan, TimeSpan, string)> ScheduleParameters { get; set; }
        public List<ClassScheduleViewModel> ClassSchedules { get; set; } = new List<ClassScheduleViewModel>();

    }

    public class ClassScheduleViewModel
    {
        public TimeSpan StartTime { get; set; }
        public TimeSpan StartTimeLocal { get; set; }
        public TimeSpan EndTime { get; set; }
        public TimeSpan EndTimeLocal { get; set; }
        public string Description { get; set; }
        public string TimeText { get; set; }
        public int WeekDay { get; set; }
    }
}
