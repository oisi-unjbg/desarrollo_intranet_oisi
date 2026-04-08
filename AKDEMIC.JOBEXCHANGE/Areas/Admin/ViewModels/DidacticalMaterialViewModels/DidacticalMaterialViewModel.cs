// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.DidacticalMaterialViewModels
{
    public class DidacticalMaterialViewModel
    {
        [Required]
        [StringLength(350)]
        public string Title { get; set; }
    }

    public class DidacticalMaterialEditViewModel: DidacticalMaterialViewModel
    {
        public Guid DidacticalMaterialId { get; set; }
        [StringLength(4000)]
        public string Description { get; set; }
    }

    public class DidacticalMaterialFileViewModel
    {
        [StringLength(200)]
        public string Name { get; set; }

        public IFormFile File { get; set; }

        public Guid DidacticalMaterialId { get; set; }
    }
}
