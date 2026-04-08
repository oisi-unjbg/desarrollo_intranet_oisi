// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Models.Assistance
{
    public class RegisterAssistanceViewModel
    {
        public Guid Id { get; set; }

        public Guid CafeteriaStudentManagmentId { get; set; }

        public Guid CafeteriaDayId { get; set; }

        public bool IsAbsent { get; set; }
    }
}
