// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using AKDEMIC.REPOSITORY.Repositories.Tutoring.Templates;
using DocumentFormat.OpenXml.Office2010.ExcelAc;

namespace AKDEMIC.TUTORING.ViewModels.TemplatesViewModels
{
    public class ExportPdfProblemViewModel
    {
        public string Day { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
        public string Logo { get; set; }
        public string JsPath { get; set; }
        public DateTime Today { get; set; }
        public List<ProblemStatsTemplate> Result { get; set; }

        public int TotalCount { get; set; }

        public ExportPdfProblemViewModel()
        {
            Result = new List<ProblemStatsTemplate> { };
        }
    }
}
