// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;

namespace AKDEMIC.ADMISSION.Areas.Postulant.ViewModels.InscriptionViewModels
{
    public class ValidateViewModel
    {
        public Guid AppTermAdmissionTypeId { get; set; }
        public int SecondaryEducationType { get; set; }
        public string Document { get; set; }
        public int? Folder { get; set; }

        public List<PaymentDataViewModel> Payments { get; set; } = new List<PaymentDataViewModel>();
    }
}
