// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.PaymentRelationViewModels
{
    public class PaymentRelationViewModel
    {
        public Guid Id { get; set; }
        public bool IsUrl { get; set; }
        public string Url { get; set; }
        public IFormFile File { get; set; }

        public Guid TupaId { get; set; }
        public bool IsUrlTupa { get; set; }
        public string UrlTupa { get; set; }
        public IFormFile FileTupa { get; set; }
    }
}
