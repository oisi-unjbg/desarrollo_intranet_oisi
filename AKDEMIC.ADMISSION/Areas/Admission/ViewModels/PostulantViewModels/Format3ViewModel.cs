// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

namespace AKDEMIC.ADMISSION.Areas.Admission.ViewModels.PostulantViewModels
{
    public class Format3ViewModel
    {
        public string Image { get; set; }
        public string FullName { get; set; }
        public string Document { get; set; }
        public string Address { get; set; }
        public string CareerName { get; set; }
        public string AdmissionTypeName { get; set; }
        public int Record { get; set; } = 1;
        public string ApplicationTerm { get; set; }
    }
}
