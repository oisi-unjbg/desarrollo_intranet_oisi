// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.ConfigurationViewModels
{
    public class RoleManualViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Rol del sistema")]
        public string RoleId { get; set; }

        [Required]
        [Display(Name = "Archivo del manual")]
        public IFormFile ManualFile { get; set; }
    }
}
