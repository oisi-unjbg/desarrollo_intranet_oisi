// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Teacher.ViewModels.TeacherPortafolioViewModels
{
    public class MaterialViewModel
    {
        public DateTime? CreatedAt { get; set; }
        public string Activity { get; set; }
        public string Name { get; set; }
        public byte Type { get; set; }
        public string Url { get; set; }
    }
}
