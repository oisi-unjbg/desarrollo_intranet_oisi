// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AKDEMIC.ADMISSION.Areas.Admission.ViewModels.PostulantViewModels
{
    public class Format2ViewModel
    {
        public string Image { get; set; }
        public string PostulantImage { get; set; }
        public int Year { get; set; }
        public string Code { get; set; }

        public string Name { get; set; }
        public string PaternalSurname { get; set; }
        public string MaternalSurname { get; set; }

        public string Sex { get; set; }
        public string BirthPlace { get; set; }
        public string BirthDate { get; set; }
        public int Age { get; set; }

        public string Address { get; set; }
        public string GeographicPlace { get; set; }

        public string DocumentType { get; set; }
        public string Document { get; set; }

        public string Phonenumber { get; set; }
        public string Email { get; set; }

        public string CivilStatus { get; set; }
        public string Representative { get; set; }
        public string Discapacity { get; set; }

        public string IsWorking { get; set; }
        public string WorkActivity { get; set; }
        public string WorkType { get; set; }
        public string RacialIndentity { get; set; }

        public string School { get; set; }
        public string SchoolType { get; set; }
        public string SchoolFinished { get; set; }
        public string SchoolPlace { get; set; }


        public string Career { get; set; }
        public string CareerCode { get; set; }
        public string AdmissionTypeCode { get; set; }
        public string AdmissionTypeName { get; set; }

        public int PostulantTries { get; set; }
        public string PreparationTime { get; set; }
        public string PreparationType { get; set; }
    }
}
