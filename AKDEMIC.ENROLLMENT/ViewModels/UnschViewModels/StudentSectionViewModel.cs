// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.ViewModels.UnschViewModels
{
    public class StudentSectionViewModel
    {
        public string RelationId { get; set; }
        public bool Withdrawn { get; set; }
        public Guid StudentId { get; set; }
        public Guid CourseId { get; set; }
        public Guid TermId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public int Type { get; set; }
    }
}
