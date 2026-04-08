using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.TeacherCourseViewModel
{
    public class TeacherViewModel
    {
        public string TeacherId { get; set; }
        [Display(Name = "Nombre Completo")]
        public string FullName { get; set; }
        [Display(Name = "Escuela Profesional")]
        public string CareerName { get; set; }
        public Guid? CareerId { get; set; }
        [Display(Name = "Condición")]
        public string Condition { get; set; }
        [Display(Name = "Dedicación")]
        public string Dedication { get; set; }
        [Display(Name = "Horas Lectivas Asignadas")]
        public int TeachingHours { get; set; }
        [Display(Name = "Departamento Académico")]
        public string AcademicDepartment { get; set; }

        public ClassScheduleViewModel ClassSchedule { get; set; }

    }
}
