// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringPlanViewModels
{
    public class TutorWorkingPlanViewModel
    {
        public IFormFile WorkingPlanFile { get; set; }
    }

    public class TutorWorkingPlanEditViewModel: TutorWorkingPlanViewModel
    {
        public Guid Id { get; set; }
    }
}
