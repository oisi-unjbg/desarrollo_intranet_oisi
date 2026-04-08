// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.AgreementFormatRequestViewModels
{
    public class AgreementFormatRequestViewModel
    {
        public Guid AgreementFormatId { get; set; }

        [Required]
        [StringLength(800)]
        [Display(Name = "Observación", Prompt = "Observación")]
        public string Observation { get; set; }
    }
}
