// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.ViewModels.ExternalProcedureRequestViewModels
{
    public class ExternalUserViewModel
    {
        public Guid? ExternalUserId { get; set; }
        public string Document { get; set; }
        public byte DocumentType { get; set; }
        public string BusinessName { get; set; }
        public string Name { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
    }
}
