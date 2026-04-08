// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.LAURASSIA.ViewModels.Evaluations
{
    public class ImportQuestionsViewModel
    {
        public List<Guid> QuestionIds { get; set; }
        public Guid ExamId { get; set; }
    }
}
