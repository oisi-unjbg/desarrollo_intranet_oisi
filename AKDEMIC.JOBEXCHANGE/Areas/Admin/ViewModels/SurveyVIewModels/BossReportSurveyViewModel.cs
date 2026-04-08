// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.SurveyVIewModels
{
    public class BossReportSurveyViewModel
    {
        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Código", Prompt = "Código")]
        public string Code { get; set; }

        [Required(AllowEmptyStrings = false, ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Nombre", Prompt = "Nombre")]
        public string Name { get; set; }

        [Display(Name = "Escuela Profesional", Prompt = "Carrera")]
        public Guid? CareerId { get; set; }

        //Encuestas a jefes directos, no tienen fecha de caducidad
        //su fecha de publicacion es desde el momento que lo crean
        //El tipo es ConstantHelpers.TYPE_SURVEY.BOSS_REPORT
    }
}
