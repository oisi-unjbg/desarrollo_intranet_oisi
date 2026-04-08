// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.EconomicActivitySectionViewModels
{
    public class EconomicActivityDivisionViewModel
    {
        [Required]
        [StringLength(50)]
        public string Code { get; set; }

        [Required]
        [StringLength(500)]
        public string Name { get; set; }

        public Guid EconomicActivitySectionId { get; set; }
    }

    public class EconomicActivityDivisionEditViewModel: EconomicActivityDivisionViewModel
    {
        public Guid Id { get; set; }
    }
}
