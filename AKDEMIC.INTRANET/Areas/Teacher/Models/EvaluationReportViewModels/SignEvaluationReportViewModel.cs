// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.INTRANET.Areas.Teacher.Models.EvaluationReportViewModels
{
    public class SignEvaluationReportViewModel
    {
        public Guid Id { get; set; }
        public string FullFilePath { get; set; }
        public string ParamUrl { get; set; }
        public byte Status { get; set; }
    }
}
