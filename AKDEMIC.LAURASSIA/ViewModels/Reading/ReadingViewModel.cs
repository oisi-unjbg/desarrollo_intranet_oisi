// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.LAURASSIA.ViewModels.Reading
{
    public class ReadingViewModel
    {
        public Guid? ReadingId { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MinLength(1, ErrorMessage = "FieldMinLength")]
        [MaxLength(100, ErrorMessage = "FieldMaxLength")]
        public string Title { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        [MinLength(1, ErrorMessage = "FieldMinLength")]
        [MaxLength(300, ErrorMessage = "FieldMaxLength")]
        public string Description { get; set; }

        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public Guid ContentId { get; set; }
        public Guid SectionId { get; set; }
        
        public IFormFile Url { get; set; }
        public string Url_String { get; set; }

        public bool HasFile { get; set; }

        public List<ENTITIES.Models.Laurassia.Reading> LstReading { get; set; }

        public ReadingViewModel()
        {
        }
    }
}
