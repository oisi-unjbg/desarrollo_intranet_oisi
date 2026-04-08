// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TRANSPARENCYPORTAL.Areas.Portal.Models.AcademicRegulationViewModels
{
    public class IndexViewModel
    {
        public string DirectiveTitle { get; set; }
        public string RegulationTitle { get; set; }

        public List<DirectiveViewModel> Directives { get; set; }
    }
}
