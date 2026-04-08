// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.INTRANET.Areas.Teacher.Models.CourseViewModels
{
    public class EvaluationViewModel
    {
        public Guid? Id { get; set; }
        public Guid CourseId { get; set; }
        public Guid TermId { get; set; }
        public string Name { get; set; }
        public int Week { get; set; }
        public int Percentage { get; set; }
        public Guid? CourseUnitId { get; set; }
        public Guid? EvaluationTypeId { get; set; }
        public string Description { get; set; }
    }
}
