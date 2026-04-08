// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.LAURASSIA.ViewModels.Support
{
    public class SupportViewModel
    {
        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public Guid ConsultTypeId { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public Guid SectionId { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [Display(Name = "SupportViewModelSubject")]
        [MinLength(5, ErrorMessage = "FieldMinLength")]
        [MaxLength(30, ErrorMessage = "FieldMaxLength")]
        public String Subject { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [Display(Name = "SupportViewModelMessage")]
        [MinLength(5, ErrorMessage = "FieldMinLength")]
        [MaxLength(600, ErrorMessage = "FieldMaxLength")]
        public String Message { get; set; }

        [Display(Name = "SupportViewModelPhone")]
        [MinLength(7, ErrorMessage = "FieldMinLength")]
        [MaxLength(9, ErrorMessage = "FieldMaxLength")]
        public String Phone { get; set; }

        [Display(Name = "SupportViewModelFile")]
        public IFormFile File { get; set; }


        public List<BeginningAnnouncement> BeginningAnnouncements { get; set; }
    }
}
