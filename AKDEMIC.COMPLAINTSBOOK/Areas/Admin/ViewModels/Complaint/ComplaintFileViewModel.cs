// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Security.Policy;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.COMPLAINTSBOOK.Areas.Admin.ViewModels.Complaint
{
    public class ComplaintFileViewModel
    {
        public string Name { get; set; }
        public Guid ComplaintId { get; set; }
        public IFormFile File { get; set; }
    }
}
