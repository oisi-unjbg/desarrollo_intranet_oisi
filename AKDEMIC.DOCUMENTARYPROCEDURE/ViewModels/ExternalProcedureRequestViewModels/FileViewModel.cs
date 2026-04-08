// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using Microsoft.AspNetCore.Http;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.ExternalProcedureRequestViewModels
{
    public class FileViewModel
    {
        public string Name { get; set; }
        public IFormFile File { get; set; }
    }
}
