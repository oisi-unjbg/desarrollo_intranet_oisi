// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.ViewModels.UnschViewModels
{
    public class CourseAcademicProgramViewModel
    {
        public string Id { get; set; }

        public Guid CourseId { get; set; }
        public string CourseRelationId { get; set; }

        public Guid AcademicProgramId { get; set; }
        public string AcademicProgramRelationId { get; set; }
    }
}
