// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutoringFacultyCoordinatorViewModels
{
    public class TutoringFacultyCoordinatorViewModel
    {
        [Required]
        public string UserId { get; set; }

        [Required]
        public Guid FacultyId { get; set; }
    }

    public class TutoringFacultyCoordinatorEditViewModel: TutoringFacultyCoordinatorViewModel
    {
        public Guid Id { get; set; }
    }
}
