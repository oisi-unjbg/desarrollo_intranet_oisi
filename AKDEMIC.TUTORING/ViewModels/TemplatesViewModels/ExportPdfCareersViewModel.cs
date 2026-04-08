// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;
using System;
using AKDEMIC.REPOSITORY.Repositories.Tutoring.Templates;

namespace AKDEMIC.TUTORING.ViewModels.TemplatesViewModels
{
    public class ExportPdfCareersViewModel
    {
        public string Day { get; set; }
        public string Month { get; set; }
        public string Year { get; set; }
        public string Logo { get; set; }
        public string JsPath { get; set; }
        public DateTime Today { get; set; }
        public List<CareersStatsTemplate> Result { get; set; }

        public int TotalTutors { get; set; }
        public int TotalDataTutors { get; set; }
        public int TotalTutoringStudents { get; set; }
        public int TotalDataTutoringStudents { get; set; }
        public int TotalSingleSessions { get; set; }
        public int TotalGroupSessions1 { get; set; }
        public int TotalGroupSessions2 { get; set; }
        public int TotalGroupSessions3 { get; set; }
        public int TotalGroupSessions4 { get; set; }
        public int TotalGroupSessions5 { get; set; }
        public int TotalGroupSessions6 { get; set; }
        public int TotalGroupSessions7 { get; set; }
        public int TotalGroupSessions8 { get; set; }
        public int TotalGroupSessions9 { get; set; }
        public int TotalGroupSessions10 { get; set; }
        public int TotalGroupSessions11 { get; set; }
        public int TotalGroupSessions12 { get; set; }
        public int TotalGroupSessions13 { get; set; }
        public int TotalReferred { get; set; }
        public int TotalAttended { get; set; }
        public int QuantitySession { get; set; }
        public ExportPdfCareersViewModel()
        {
            Result = new List<CareersStatsTemplate> { };
        }
    }

}
