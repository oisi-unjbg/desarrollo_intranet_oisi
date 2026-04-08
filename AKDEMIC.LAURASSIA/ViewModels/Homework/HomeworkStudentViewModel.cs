// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.LAURASSIA.ViewModels.Homework
{
    public class HomeworkStudentViewModel
    {
        public Guid HomeworkId { get; set; }
        public List<HomeworkStudentFilesViewModel> Files { get; set; }
    }

    public class HomeworkStudentFilesViewModel
    {
        public string Url { get; set; }
        public string Name { get; set; }
    }
}
