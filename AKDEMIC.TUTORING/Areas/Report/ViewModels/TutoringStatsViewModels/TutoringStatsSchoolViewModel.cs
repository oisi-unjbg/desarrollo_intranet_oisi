// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.TUTORING.Areas.Report.ViewModels.TutoringStatsViewModels
{
    public class TutoringStatsSchoolViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; }

        public string TermName { get; set; }

        public Guid TermId { get; set; }
    }
}
