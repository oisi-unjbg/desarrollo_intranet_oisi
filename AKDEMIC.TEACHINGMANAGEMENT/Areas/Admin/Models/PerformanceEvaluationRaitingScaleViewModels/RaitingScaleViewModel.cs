// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using DocumentFormat.OpenXml.Office2010.Excel;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.PerformanceEvaluationRaitingScaleViewModels
{
    public class RaitingScaleViewModel
    {
        public Guid? Id { get; set; }
        public byte MaxScore { get; set; }
        public string Description { get; set; }
        public byte Value { get; set; }
    }
}
