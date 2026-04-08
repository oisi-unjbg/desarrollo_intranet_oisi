// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Models.ContactMessage
{
    public class ContactMessageViewModel
    {
        public Guid? Id { get; set; }
        public string UserId { get; set; }
        public string Description { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
    }
}
