// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.AccountViewModels
{
    public class RegisterExternalUserViewModel
    {
        public string Message { get; set; }
        public string Name { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public byte DocumentType { get; set; }
        public string Document { get; set; }
        public byte Sex { get; set; }
        public string Email { get; set; }
        public string BirthDate { get; set; }
        public string PhoneNumber { get; set; }
        public string Address { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid ProvinceId { get; set; }
        public Guid DistrictId { get; set; }
        public string Password { get; set; }
        public string ConfirmPassword { get; set; }
        public string TermsAndConditionsDescription { get; set; }
        public bool TermsAndConditions { get; set; }
    }
}
