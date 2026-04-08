// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.Areas.Admission.ViewModels.AdmittedViewModels
{
    public class EntrantRegisterViewModel
    {
        public string Term { get; set; }
        public string HeaderText { get; set; }
        public string Resolution { get; set; }
        public string Image { get; set; }
        public string Year { get; set; }

        //public List<EntrantRegisterCareerViewModel> Careers { get; set; }

        public string CareerCode { get; set; }
        public string CareerName { get; set; }
        public List<EntrantRegisterPostulantViewModel> Postulants { get; set; } = new List<EntrantRegisterPostulantViewModel>();
    }

    public class EntrantRegisterCareerViewModel
    {
        public string Code { get; set; }
        public string Career { get; set; }
        public List<EntrantRegisterPostulantViewModel> Postulants { get; set; }
    }

    public class EntrantRegisterPostulantViewModel
    {
        public string Code { get; set; }
        public string Document { get; set; }
        public string FullName { get; set; }
        public string AdmissionType { get; set; }
        public string Picture { get; set; }
        public string PhoneNumber1 { get; set; }
        public string PhoneNumber2 { get; set; }
        public string School { get; set; }
        public int SchoolType { get; set; }
        public string Address { get; set; }
    }
}
