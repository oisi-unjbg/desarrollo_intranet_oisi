// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.SpecialEnrollmentFeeDetailViewModels
{
    public class SpecialEnrollmentFeeDetailViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [Display(Name = "Créditos Mínimos")]
        public decimal MinCredits { get; set; }

        [Required]
        [Display(Name = "Créditos Máximos")]
        public decimal MaxCredits { get; set; }

        [Required]
        [Display(Name = "Número de Cuota")]
        public int FeeNumber { get; set; }

        [Required]
        [Display(Name = "Fecha Emisión")]
        public string IssueDate { get; set; }

        [Required]
        [Display(Name = "Fecha Vencimiento")]
        public string DueDate { get; set; }
    }
}
