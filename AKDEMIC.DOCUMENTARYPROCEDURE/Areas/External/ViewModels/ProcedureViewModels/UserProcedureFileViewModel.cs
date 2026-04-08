// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.External.ViewModels.ProcedureViewModels
{
    public class UserProcedureFileViewModel
    {
        public Guid? Id { get; set; }
        public string Name { get; set; }
        public string Code { get; set; }
        public decimal? Cost { get; set; }
        public IFormFile File { get; set; }
        public string FilName { get; set; }
    }
}
