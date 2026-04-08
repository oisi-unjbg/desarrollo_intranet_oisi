// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.INTRANET.Areas.Teacher.Models.CourseViewModels
{
    public class CourseEvaluationViewModel
    {
        public string CourseFullName { get; set; }
        public string TermName { get; set; }
        public Guid CourseId { get; set; }
        public Guid TermId { get; set; }
        public bool CanEdit { get; set; }
    }
}
