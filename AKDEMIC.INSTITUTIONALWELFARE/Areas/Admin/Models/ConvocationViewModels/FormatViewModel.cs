// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.ConvocationViewModels
{
    public class FormatViewModel
    {
        public Guid? Id { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string FileUrl { get; set; }
        public byte ToDo { get; set; }
        public IFormFile File { get; set; }
    }
}
