using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Areas.Admin.Models.ConfigurationViewModels
{
    public class ConfigurationViewModel
    {
        [Display(Name = "Cantidad de Sesiones Grupales")]
        public int QuantityTutoringSession { get; set; }

        [Display(Name = "Porcentaje de Tutores para la calificación aprobada (VERDE)")]
        public decimal GreenPassPercentage { get; set; }

        [Display(Name = "Porcentaje de Tutores para la calificación regular (AMARILLO)")]
        public decimal YellowPassPercentage { get; set; }
        [Display(Name = "Ciclo mínimo del Tutor-Alumno")]
        public int QuantityCurrentAcademicYear { get; set; }
        public bool TutoringWelfareIntegrated { get; set; }
        public bool TutorTeacherWithOutAcademicCharge { get; set; } //Por defecto estará desactivado, por lo que para que un docente sea tutor necesita estar asignado a una seccion en este periodo

        public bool PermitCrossSchedule { get; set; } // Permite cruce de horarios
        [Display(Name = "Oficina de Soporte equivalente a psicología")]
        public Guid? PsychologySupportOffice { get; set; }

    }
}
