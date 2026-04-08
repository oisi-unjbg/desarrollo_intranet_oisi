// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AKDEMIC.ADMISSION.ViewModels.ProfileViewModels
{
    public class ProfileViewModel
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string PictureUrl { get; set; }
        public string Dni { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; } //Correo institucional
        public string PersonalEmail { get; set; }
        public string PhoneNumber { get; set; }
    }
}
