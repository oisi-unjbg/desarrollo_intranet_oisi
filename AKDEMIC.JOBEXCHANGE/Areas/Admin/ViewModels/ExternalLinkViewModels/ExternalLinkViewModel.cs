// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.ExternalLinkViewModels
{
    public class ExternalLinkViewModel
    {
        public string Description { get; set; }
        public string ExternalUrl { get; set; }
        public IFormFile ImageFile { get; set; }
        public string ImageUrl { get; set; }
        public int Type { get; set; }
    }

    public class ExternalLinkEditViewModel : ExternalLinkViewModel
    {
        public Guid Id { get; set; }
    }
}
