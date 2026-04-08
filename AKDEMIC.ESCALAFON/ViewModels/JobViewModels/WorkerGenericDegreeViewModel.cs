// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;

namespace AKDEMIC.ESCALAFON.ViewModels.JobViewModels
{
    public class WorkerGenericDegreeViewModel
    {
        public string UserName { get; set; }
        public string Name { get; set; }
        public string Speciality { get; set; }
        public Guid InstitutionId { get; set; }
        public byte InstitutionType { get; set; }
        public DateTime ExpeditionDate { get; set; }
        public int DegreeType { get; set; } //0 - Bachiller ; 1 - Titulo ; 2 - Maestria ; 3 - Doctorado
    }
}
