// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.SERVER.Areas.Admin.Models.SliderModels
{
    public class SliderModel
    {
        public Guid? Id { get; set; }
        public IFormFile File { get; set; }
        public string UrlFile { get; set; }
    }
}
