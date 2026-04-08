// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.AcademicAgreement
{
    public class PdfViewModel
    {
        public string Logo { get; set; }

        public string SubheaderText { get; set; }

        public string HeaderText { get; set; }

        public string SuperiorText { get; set; }

        public List<PdfAgreementViewModel> Agreements { get; set; }
    }

    public class PdfAgreementViewModel
    {
        public string Code { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public string AcademicAgreementTypes { get; set; }

        public string PersonInCharge { get; set; }

        public string HasBeenRenovated { get; set; }

        public string ResolutionNumber { get; set; }

        public string StartDate { get; set; }

        public string EndDate { get; set; }

        public string Status { get; set; }

        public string Type { get; set; }
    }
}
