using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Overrides;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.JOBEXCHANGE.Areas.Company.ViewModels.JobOfferViewModels
{
    public class EditViewModel
    {
        public Guid Id { get; set; }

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
