// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.JobOfferManagementViewModels
{
    public class JobOfferEditViewModel
    {
        public Guid Id { get; set; }

        [Required]
        public Guid CompanyId { get; set; }
        public string CompanyName { get; set; }

        [Required]
        [Display(Name = "Nombre del Puesto")]
        public string Position { get; set; }

        [Required]
        [Display(Name = "Lugar")]
        public string Location { get; set; }

        [Display(Name = "Área")]
        public string Area { get; set; }

        [Display(Name = "Tipo de Trabajo")]
        public byte WorkType { get; set; } //Full time, part time

        [Display(Name = "Remuneración")]
        public decimal Salary { get; set; }

        [Required]
        [Display(Name = "Requisitos")]
        public string Requirements { get; set; }

        [Required]
        [Display(Name = "Beneficios")]
        public string Benefits { get; set; }

        [Required]
        [Display(Name = "Funciones y Responsabilidades")]
        public string Functions { get; set; }

        [Display(Name = "Nivel del postulante")]
        public byte Type { get; set; } //Practicante Pre, Practicante Pro, Egresado

        [Display(Name = "Formación mínima requerida")]
        public byte MinimumFormationRequired { get; set; } //Bachiller, Titulado, Maestría, Doctorado, No requiere

        [Display(Name = "Vacantes disponibles")]
        public int Vacancies { get; set; } = 1;

        [Display(Name = "Inicio de publicación")]
        public string StartDate { get; set; }

        [Display(Name = "Fin de publicación")]
        public string EndDate { get; set; }

        [Display(Name = "Habilidades requeridas")]
        public List<string> Abilities { get; set; }

        [Display(Name = "Idiomas")]
        public List<string> Languages { get; set; }

        [Display(Name = "Carreras requeridas")]
        public List<Guid> Careers { get; set; }

        public bool HasDocument { get; set; }

        [DataType(DataType.Upload)]
        [Extensions("pdf", ErrorMessage = ConstantHelpers.MESSAGES.VALIDATION.FILE_EXTENSIONS)]
        public IFormFile DocumentFile { get; set; }

        public List<SelectListItem> CareerSelectItems { get; set; }

        public Dictionary<string, string> LaguageLabels { get; set; }

        public Dictionary<string, string> AbilitiesLabels { get; set; }

        public List<SelectListItem> WorkTypes { get; set; }

        public List<SelectListItem> Types { get; set; }

        public List<SelectListItem> MinimumFormationRequireds { get; set; }
    }
}
