// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.JOBEXCHANGE.ViewModels.EventViewModels
{
    public class RegisterToEventViewModel
    {
        public Guid EventId { get; set; }

        [Required]
        [Display(Name = "Nombres", Prompt = "Nombres")]
        public string Name { get; set; }
        [Required]
        [Display(Name = "Apellido Paterno", Prompt = "Apellido Paterno")]
        public string PaternalSurname { get; set; }
        [Required]
        [Display(Name = "Apellido Materno", Prompt = "Apellido Materno")]
        public string MaternalSurname { get; set; }
        [Required]
        [Display(Name = "Tipo de Documento", Prompt = "Tipo de Documento")]
        public int DocumentType { get; set; }
        [Required]
        [Display(Name = "Número de Documento", Prompt = "Número de Documento")]
        public string DocumentNumber { get; set; }
        [Display(Name = "Teléfono", Prompt = "Teléfono")]
        public string PhoneNumber { get; set; }
    }

    public class RegisterToEventAsUserViewModel
    {
        public Guid EventId { get; set; }

        [Required]
        public string UserName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
    }
}
