// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherCourseViewModel
{
    public class NonTeachingLoadScheduleViewModel
    {
        public Guid? Id { get; set; }
        public Guid TermId { get; set; }
        public string TeacherId { get; set; }
        public Guid NonTeachingLoadId { get; set; }
        public string StartTime { get; set; }
        public string EndTime { get; set; }
        public int WeekDay { get; set; }
    }
}
