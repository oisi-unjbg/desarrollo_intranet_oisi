// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.SchoolViewModels
{
    public class SchoolViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Código modular")]
        public string ModularCode { get; set; }

        [Required]
        [Display(Name = "Código de local")]
        public string LocalCode { get; set; }

        [Required]
        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Dirección")]
        public string Address { get; set; }

        [Required]
        [Display(Name = "Departamento")]
        public Guid DepartmentId { get; set; }

        [Required]
        [Display(Name = "Provincia")]
        public Guid ProvinceId { get; set; }

        [Required]
        [Display(Name = "Distrito")]
        public Guid DistrictId { get; set; }

        [Required]
        [Display(Name = "Ubigeo")]
        public string UbigeoCode { get; set; }

        [Required]
        [Display(Name = "Tipo de gestión")]
        public byte Type { get; set; }

        [Display(Name = "Forma")]
        public bool IsSchooled { get; set; }
    }
}
