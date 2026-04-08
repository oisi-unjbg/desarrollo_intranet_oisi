// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Office2010.ExcelAc;

namespace AKDEMIC.INTRANET.Areas.Teacher.Models.GradeCorrectionViewModels
{
    public class GradeSelectViewModel
    {
        public string Text { get; set; }
        public List<GradeSelectChildrenViewModel> Children { get; set; }
    }

    public class GradeSelectChildrenViewModel
    {
        public Guid Id { get; set; }
        public string Text { get; set; }
        public byte Type { get; set; }
    }
}
