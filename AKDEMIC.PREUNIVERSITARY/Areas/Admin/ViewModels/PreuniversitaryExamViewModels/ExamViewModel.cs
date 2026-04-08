// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.ViewModels.PreuniversitaryExamViewModels
{
    public class ExamViewModel
    {
        public Guid? Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public decimal MinimumScore { get; set; }
        public int Weight { get; set; }
        public string DateEvaluation { get; set; }
        public Guid PreuniversitaryTermId { get; set; }
    }
}
