// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Tutoring.Models.TutoringAttendanceViewModels
{
    public class TutoringAttendanceProblemViewModel
    {
        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Atención", Prompt = "Atención")]
        public Guid TutoringAttendanceId { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Problema", Prompt = "Problema")]
        public Guid TutoringProblemId { get; set; }
    }
}
