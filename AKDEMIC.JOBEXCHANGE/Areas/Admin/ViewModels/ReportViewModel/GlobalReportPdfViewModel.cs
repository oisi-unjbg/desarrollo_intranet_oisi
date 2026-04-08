// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using AKDEMIC.REPOSITORY.Repositories.Generals.Templates.Student;
using System.Collections.Generic;
using DocumentFormat.OpenXml.Office2010.ExcelAc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ReportViewModel
{
    public class GlobalReportPdfViewModel
    {
        public string Logo { get; set; }
        public List<StudentJobExchangeReportTemplate> Students { get; set; }
    }
}
