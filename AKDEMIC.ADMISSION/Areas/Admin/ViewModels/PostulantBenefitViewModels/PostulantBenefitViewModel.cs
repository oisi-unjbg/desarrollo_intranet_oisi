// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.PostulantBenefitViewModels
{
    public class PostulantBenefitViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Nombre")]
        public string Name { get; set; }

        [Required]
        [Display(Name = "Apellido paterno")]
        public string PaternalSurname { get; set; }

        [Required]
        [Display(Name = "Apellido materno")]
        public string MaternalSurname { get; set; }

        [Required]
        [Display(Name = "Documento")]
        public string Document { get; set; }

        [Required]
        [Display(Name = "Padre/Madre")]
        public string ParentUserId { get; set; }

        [Required]
        [Display(Name = "Proceso de admisión")]
        public Guid ApplicationTermId { get; set; }
    }
}
