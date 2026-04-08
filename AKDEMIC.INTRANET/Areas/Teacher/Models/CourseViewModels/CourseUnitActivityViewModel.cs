// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.INTRANET.Areas.Teacher.Models.CourseViewModels
{
    public class CourseUnitActivityViewModel
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public int Week { get; set; }
        public int Order { get; set; }
        public Guid CourseUnitId { get; set; }
    }
}
