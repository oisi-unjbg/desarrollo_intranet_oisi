using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Postulant.Models.AcademicAgreement
{
    public class AcademicAgreementViewModel
    {
        public Guid Id { get; set; }
        [Display(Name = "Nombre")]
        public string Name { get; set; }
        [Display(Name = "Descripción")]
        public string Description { get; set; }
        [Display(Name = "Fecha inicio")]
        public string StartDate { get; set; }
        [Display(Name = "Carrera")]
        public string CareerName { get; set; }
        [Display(Name = "Tipo")]
        public byte Type { get; set; }
        [Display(Name = "Facultad")]
        public string FacultyName { get; set; }
        [Display(Name = "Tipo")]
        public string TypeName { get; set; }
        [Display(Name = "Banner")]
        public string UrlBanner { get; set; }
        [Display(Name = "Requerimientos")]
        public string UrlRequirement { get; set; }

        public bool? SignedUp { get; set; }
    }
}
