// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.AgreementTemplateViewModels
{
    public class AgreementTemplateViewModel
    {
        [Required]
        [StringLength(300)]
        [Display(Name = "Título", Prompt = "Título")]
        public string Title { get; set; }

        [Required]
        [DataType(DataType.Upload, ErrorMessage = "La extensión no es valida")]
        [Extensions("pdf,doc,docx", ErrorMessage = "La extensión no es valida")]
        [Display(Name = "Archivo", Prompt = "Archivo")]
        public IFormFile File { get; set; }
    }

    public class AgreementTemplateEditViewModel
    {
        public Guid AgreementTemplateId { get; set; }

        [Required]
        [StringLength(300)]
        [Display(Name = "Título", Prompt = "Título")]
        public string Title { get; set; }

        [DataType(DataType.Upload, ErrorMessage = "La extensión no es valida")]
        [Extensions("pdf,doc,docx", ErrorMessage = "La extensión no es valida")]
        [Display(Name = "Archivo", Prompt = "Archivo")]
        public IFormFile File { get; set; }
    }
}
