// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TransferTeacherViewModels
{
    public class TeacherViewModel
    {
        public Guid TermId { get; set; }
        public string FullName { get; set; }
        public string TeacherId { get; set; }
    }
}
