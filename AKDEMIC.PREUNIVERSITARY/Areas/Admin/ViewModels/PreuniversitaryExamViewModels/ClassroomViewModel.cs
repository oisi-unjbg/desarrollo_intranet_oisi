// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using AKDEMIC.ENTITIES.Models.Enrollment;
using System;
using System.Collections.Generic;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.ViewModels.PreuniversitaryExamViewModels
{
    public class ClassroomViewModel
    {
        public Guid? Id { get; set; }
        public Guid ClassroomId { get; set; }
        public int Vacancies { get; set; }
        public Guid PreuniversitaryExamId { get; set; }
        public Classroom Classroom { get; set; }
        public List<string> UsersId { get; set; }
    }
}
