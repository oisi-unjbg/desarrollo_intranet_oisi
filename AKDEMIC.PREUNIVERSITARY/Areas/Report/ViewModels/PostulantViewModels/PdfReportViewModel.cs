// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Report.ViewModels.PostulantViewModels
{
    public class PdfReportViewModel
    {
        public string Term { get; set; }

        public string Logo { get; set; }
        public string SuperiorText { get; set; }
        public string HeaderText { get; set; }
        public string SubheaderText { get; set; }

        public List<PdfReportPostulantViewModel> Postulants { get; set; }
    }
    public class PdfReportPostulantViewModel
    {
        public string Document { get; set; }
        public string Code { get; set; }
        public string WebCode { get; set; }
        public string Name { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }
        public string Term { get; set; }
        public string Career { get; set; }
        public string IsPaid { get; set; }
    }
}
