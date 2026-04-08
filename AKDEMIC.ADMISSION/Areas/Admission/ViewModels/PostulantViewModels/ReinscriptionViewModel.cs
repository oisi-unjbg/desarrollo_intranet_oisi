// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ADMISSION.Areas.Admission.ViewModels.PostulantViewModels
{
    public class ReinscriptionViewModel
    {
        public Guid PostulantId { get; set; }
        public Guid ApplicationTermId { get; set; }
        public Guid AdmissionTypeId { get; set; }
    }
}
