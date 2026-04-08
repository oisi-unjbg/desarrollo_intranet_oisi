// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Tutoring.Models.TutoringStudentViewModels
{
    public class HistoryReferredTutoringStudentViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Horario de Sesión")]
        public string Session { get; set; }

        [Display(Name = "Referido por")]
        public string NameAttend { get; set; }

        [Display(Name = "Referido el")]
        public DateTime? SendTime { get; set; }

        [Display(Name = "Referido a")]
        public string SupportOfficeName { get; set; }

        [Display(Name = "Observación")]
        public string Observation { get; set; }

        [Display(Name = "Problemas")]
        public string Problems { get; set; }
    }
}
