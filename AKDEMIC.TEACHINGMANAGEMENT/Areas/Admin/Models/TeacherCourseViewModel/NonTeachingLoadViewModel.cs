// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherCourseViewModel
{
    public class NonTeachingLoadViewModel
    {
        public Guid? Id { get; set; }
        public string TeacherId { get; set; }
        public Guid TermId { get; set; }
        public string Name { get; set; }
        public string Resolution { get; set; }
        public string Location { get; set; }
        public string StartDate { get; set; }
        public string EndDate { get; set; }
        public int Minutes { get; set; }
        public Guid TeachingLoadTypeId { get; set; }
        public Guid? TeachingLoadSubtypeId { get; set; }
        public Guid? RelatedCourseId { get; set; }
    }
}
