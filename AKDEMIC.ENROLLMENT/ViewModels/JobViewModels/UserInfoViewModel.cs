// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AKDEMIC.ENROLLMENT.ViewModels.JobViewModels
{
    public class UserInfoViewModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public string Name { get; set; }
        public string Dni { get; set; }
        public bool IsStudent { get; set; }
        public bool IsTeacher { get; set; }
        public string Roles { get; set; }
        public string Curriculum { get; set; }
        public string CareerCode { get; set; }
        public string CareerName { get; set; }
        public string FacultyCode { get; set; }
        public string FacultyName { get; set; }

    }

    public class UserEmailViewModel
    {
        public string UserName { get; set; }
        public string Email { get; set; }
    }
}
