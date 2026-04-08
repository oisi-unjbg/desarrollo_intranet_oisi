// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.INTRANET.Areas.Teacher.Models.SyllabusViewModels
{
    public class AttachSolicitudeViewModel
    {
        public Guid TermId { get; set; }
        public Guid CourseId { get; set; }
        public Guid CurriculumId { get; set; }
        public Guid SyllabusRequestId { get; set; }

        [Display(Name = "Sílabo")]
        public IFormFile File { get; set; }
    }
}
