using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.AcademicAgreement
{
    public class AgreementViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Código")]
        [Required(ErrorMessage = "{0} requerido")]
        public string Code { get; set; }

        [Display(Name = "Nombre")]
        [Required(ErrorMessage = "{0} requerido")]
        public string Name { get; set; }

        [Display(Name = "Finalidad del convenio")]
        [Required(ErrorMessage = "{0} requerida")]
        public string Description { get; set; }

        [Display(Name = "Fecha inicio")]
        public string StartDate { get; set; }

        [Display(Name = "Fecha fin")]
        public string EndDate { get; set; }

        [Display(Name = "Fecha de registro")]
        public string RegistrationDate { get; set; }

        [Display(Name = "Fecha de resolución / oficio")]
        public string ResolutionDate { get; set; }

        [Display(Name = "Núm. Resolución / Oficio")]
        public string ResolutionNumber { get; set; }

        [Display(Name = "Estado")]
        public int Status { get; set; }

        [Display(Name = "Tipo")]
        public List<Guid> Type { get; set; }

        [Display(Name = "Archivo")]
        public IFormFile File { get; set; }
        [Display(Name = "Url del Archivo")]
        public string UrlFile { get; set; }

        [Display(Name = "Persona Responsable")]
        [Required(ErrorMessage = "{0} requerido")]
        public string PersonInCharge { get; set; }

        public byte FileType { get; set; }

        [Display(Name = "Facultades")]
        public List<Guid> FacultyIds { get; set; }
    }
}
