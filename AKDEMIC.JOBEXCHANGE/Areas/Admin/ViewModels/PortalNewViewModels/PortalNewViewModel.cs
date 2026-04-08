// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.PortalNewViewModels
{
    public class PortalNewViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Título")]
        public string Title { get; set; }

        [Display(Name = "Descripción")]
        public string Description { get; set; }

        [Display(Name = "Fecha de publicación")]
        public string PublishDate { get; set; }
        [DataType(DataType.Upload)]
        public IFormFile Picture { get; set; }
        public string PictureUrl { get; set; }
    }
}
