using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ACADEMICEXCHANGE.Areas.Admin.Models.Postulation
{
    public class PostulationViewModel
    {
        public Guid Id { get; set; }
        [Display(Name = "Nombre de la Beca")]
        public string ScholarshipName { get; set; }
        [Display(Name = "Programa")]
        public string ProgramName { get; set; }
        [Display(Name = "Dirigido")]
        public string TargetName { get; set; }
        [Display(Name = "Fecha de Postulación")]
        public string ApplicationDate { get; set; }
        [Display(Name = "Estado")]
        public byte State { get; set; }
        [Display(Name = "Admitido")]
        public bool? Admitted { get; set; }
        [Display(Name = "Comentario")]
        public string Commentary { get; set; }
        [Display(Name = "Escuela Profesional a la que Postula")]
        public string CareerApply { get; set; }
        public bool ExternalUser { get; set; }
        public bool HasUserResponse { get; set; }
    }
}
