// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.CourseSyllabusViewModels
{
    public class CourseSyllabusObservationViewModel
    {
        public Guid SyllabusTeacherRequestId { get; set; }
        public Guid CourseSyllabusId { get; set; }
        public string Description { get; set; }
    }
}
