// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;

namespace AKDEMIC.ENROLLMENT.ViewModels.JobViewModels.MoodleService
{
    public class SuccessResponse
    {
        public List<Warning> warnings { get; set; }
    }

    public class Warning
    {
        public string warning { get; set; }
    }
}
