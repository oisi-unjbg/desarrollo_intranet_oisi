// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AKDEMIC.INTRANET.Areas.Report.ViewModels.EntryRegistrationReportViewModels
{
    public class ReportPdfViewModel
    {
        public string Logo { get; set; }
        public string Header { get; set; }
        public string SubHeader { get; set; }
        public string Book { get; set; }
        public string Sheet { get; set; }
        public string OperationCode { get; set; }
        public string PaymentDate { get; set; }

        public string InscriptionDate { get; set; }
        public string Code { get; set; }
        public string Faculty { get; set; }
        public string Career { get; set; }
        public string AdmissionType { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public string Name { get; set;}
        public string FullName { get; set;}
        public string BirthDate { get; set; }
        public int CivilStatus { get; set; }
        public string Document { get; set; }
        public int Sex { get; set; }
        public string Department { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string SchoolName { get; set; }
        public string SchoolProvince { get; set; }
        public int SchoolType { get; set; }
        public int SchoolEndYear { get; set; }
    }
}
