// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.ViewModels.JobViewModels
{
    public class TeacherUserViewModel
    {
        public string UserName { get; set; }
        public string FullName { get; set; }
        public int State { get; set; }
        public bool IsActive { get; set; }
        public Guid AcademicDepartmentId { get; set; }
        public string AcademicDepartmentRelationId { get; set; }
        public string AcademicDepartmentName { get; set; }
    }

    public class UserViewModel
    {
        public string UserName { get; set; }
        public string Paternal { get; set; }
        public string Maternal { get; set; }
        public string Name { get; set; }
    }
}
