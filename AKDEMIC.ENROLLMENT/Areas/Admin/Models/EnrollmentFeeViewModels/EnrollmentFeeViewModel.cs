// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentFeeViewModels
{
    public class EnrollmentFeeViewModel
    {
        public Guid Id { get; set; }

        public Guid EnrollmentFeeTermId { get; set; }

        [Display(Name = "Monto Total")]
        public decimal Total { get; set; }

        [Display(Name = "Nro. Cuotas")]
        public int FeeCount { get; set; }

        public List<EnrollmentFeeDetailViewModel> Details { get; set; }
    }
}
