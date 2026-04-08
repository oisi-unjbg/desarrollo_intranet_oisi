// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.INTRANET.Areas.Admin.Models.SpecialCaseViewModels
{
    public class UpdateGradeViewModel
    {
        public Guid AcademicHistoryId { get; set; }
        public Guid Id { get; set; }
        public decimal Grade { get; set; }
        public IFormFile Resolution { get; set; }
        public string PIN { get; set; }
    }
}
