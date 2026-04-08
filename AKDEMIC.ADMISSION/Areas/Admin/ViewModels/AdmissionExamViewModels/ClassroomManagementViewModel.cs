using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.AdmissionExamViewModels
{
    public class ClassroomManagementViewModel
    {
        public Guid Id { get; set; }

        public string Exam { get; set; }

        public DateTime DateTime { get; set; }

        public string Date { get; set; }

        public string Time { get; set; }

        public string AdmissionTypes { get; set; }

        public bool HasStudentsAsigned { get; set; }

        public bool EnableRandomTeacher { get; set; }

        public bool EnablePostulantUpload { get; set; }

        [Display(Name = "Aula asignada")]
        public Guid ClassroomId { get; set; }

        [Display(Name = "Pabellón asignado")]
        public Guid BuildingId { get; set; }

        [Display(Name = "Nro. de vacantes")]
        public int Vacancies { get; set; }

        [Display(Name = "Profesores encargados del aula")]
        public List<Guid> Teachers { get; set; }

        [Display(Name = "Canal")]
        public Guid ChannelId { get; set; }

        [Display(Name = "Escuelas")]
        public List<Guid> Careers { get; set; }
    }
}
