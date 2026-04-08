// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.Postulation
{
    public class PostulationReportViewModel
    {

        public string InstitutionName { get; set; }

        public string Logo { get; set; }

        public List<LstPostulationViewModel> Postulations { get; set; }
    }

    public class LstPostulationViewModel
    {
        public string CreatedAt { get; set; }
        public string UserName { get; set; }
        public string PostulationEmail { get; set; }
        public string ScholarShipName { get; set; }
        public string StateText { get; set; }
    }
}
