// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.CORE.Helpers;

namespace AKDEMIC.INTRANET.Areas.Teacher.Models.NonTeachingLoadViewModels
{
    public class ComplementaryNonTeachingLoadViewModel
    {
        [Display(Name = "Id")]
        public Guid? Id { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Minutos", Prompt = "Minutos")]
        public int Minutes { get; set; }

        [Required(ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.REQUIRED)]
        [Display(Name = "Tipo de Carga", Prompt = "Tipo de Carga")]
        public Guid TeachingLoadTypeId { get; set; }
    }
}
