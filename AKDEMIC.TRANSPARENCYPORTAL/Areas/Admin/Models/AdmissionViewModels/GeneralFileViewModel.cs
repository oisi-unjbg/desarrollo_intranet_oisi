// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Admin.Models.AdmissionViewModels
{
    public class GeneralFileViewModel
    {
        public Guid Id { get; set; }

        public Guid GeneralId { get; set; }

        public string Name { get; set; }

        public bool IsLink { get; set; }

        public string Link { get; set; }

        public IFormFile File { get; set; }
    }
}
