using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TUTORING.Areas.TutoringStudent.ViewModels.TutoringSessionViewModels
{
    public class TutoringSessionViewModel
    {
        [Display(Name = "Id")]
        public Guid? Id { get; set; }

        [Display(Name = "Sede")]
        public Guid CampusId { get; set; }

        [Display(Name = "Pabellón")]
        public Guid BuildingId { get; set; }

        [Display(Name = "Aula")]
        public Guid ClassroomId { get; set; }

        [Display(Name = "Empieza")]
        public string Start { get; set; }

        [Display(Name = "Termina")]
        public string End { get; set; }

        [Display(Name = "Fecha")]
        public string Date { get; set; }

        [Display(Name = "Valoración")]
        public double Grade { get; set; }

        [Display(Name = "Estado")]
        public string Absent { get; set; }
        [Display(Name = "Enlace Video Conferencia")]
        public string UrlConference { get; set; }
        [Display(Name = "Télefono del Docente")]
        public string PhoneTeacher { get; set; }
    }
}
