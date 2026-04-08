// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Tutoring.Models.TutoringStudentViewModels
{
    public class TutoringSessionAttendanceViewModel
    {
        [Display(Name = "Id", Prompt = "Id")]
        public Guid TutoringSessionStudentId { get; set; }

        [Display(Name = "Sesión", Prompt = "Sesión")]
        public Guid TutoringSessionId { get; set; }

        [Display(Name = "Tutorado", Prompt = "Tutorado")]
        public Guid TutoringStudentId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Problema", Prompt = "Problema")]
        public Guid TutoringProblemId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Observación", Prompt = "Observación")]
        public string Observation { get; set; }
    }
}
