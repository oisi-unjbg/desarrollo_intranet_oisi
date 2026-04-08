// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.ViewModels.JobViewModels
{
    public class StudentAdmissionViewModel
    {
        public string UserName { get; set; }
        public string NewUserName { get; set; }

        public string CareerCode { get; set; }

        public DateTime? AdmissionDate { get; set; }
    }

    public class UserUnajmaDataViewModel
    {
        public string Id { get; set; }
        public string UserName { get; set; }
        public string NormalizedUserName { get; set; }
        public string Dni { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public string Name { get; set; }
    }

    public class UserWebUpdateViewModel
    {
        public string Id { get; set; }
        public string UserWeb { get; set; }
    }

    public class StudentCampusViewModel
    {
        public string UserName { get; set; }
        public string CareerName { get; set; }
        public string CampusCode { get; set; }
    }

    public class GenericUsersDataViewModel
    {
        public string Id { get; set; } //Id del ApplicationUser
        public string UserName { get; set; }
        public string NewUserName { get; set; }
    }

    public class StudentFirstEnrollmentViewModel
    {
        public string UserName { get; set; }
        public Guid FirstEnrollmentTermId { get; set; }
        public DateTime FirstEnrollmentDate { get; set; }
    }

    public class UnjbgUserPwdViewModel
    {
        public string UserName { get; set; }
        public string Password { get; set; }
    }

}
