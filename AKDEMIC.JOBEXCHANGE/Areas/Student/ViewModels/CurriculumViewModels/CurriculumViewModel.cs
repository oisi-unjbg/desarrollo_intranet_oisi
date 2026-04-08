// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.CurriculumViewModels
{
    public class CurriculumViewModel
    {
        public Guid CurriculumVitaeId { get; set; }
        public Guid StudentId { get; set; }
        public string Name { get; set; }
        public string PaternalSurName { get; set; }
        public string MaternalSurName { get; set; }
        public string Birthday { get; set; }
        public string Career { get; set; }
        public string Description { get; set; }
        public string Document { get; set; }
        public string File { get; set; }
        public bool HasDocument { get; set; }
        public string Linkedin { get; set; }

        public string Dni { get; set; }
        public string Sex { get; set; }
        public string Department { get; set; }
        public string Province { get; set; }
        public string District { get; set; }
        public string CivilStatus { get; set; }
        public string PhoneNumber { get; set; }

        public string DriverLicenseCode { get; set; }
        public string DriverLicenseCategory { get; set; }
        public int TiutionStatus { get; set; }
        public string TiutionStatusText { get; set; }
        public string TiutionNumber { get; set; }
        public string DisabilityCertificatePath { get; set; }
    }
}
