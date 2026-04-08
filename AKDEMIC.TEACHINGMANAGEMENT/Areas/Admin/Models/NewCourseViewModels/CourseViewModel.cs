using AKDEMIC.CORE.Helpers;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.NewCourseViewModels
{
    public class CourseViewModel
    {

        [Display(Name = "Horas de Práctica", Prompt = "Horas de Práctica")]
        public byte PracticalHours { get; set; }
        [Display(Name = "Horas de Teoría", Prompt = "Horas de Teoría")]
        public byte TheoreticalHours { get; set; }
        [Display(Name = "Horas Virtuales", Prompt = "Horas Virtuales")]
        public byte VirtualHours { get; set; }
        [Display(Name = "Horas Seminario", Prompt = "Horas Seminario")]
        public byte SeminarHours { get; set; }
        [Display(Name = "Total Horas", Prompt = "Total Horas")]
        public int TotalHours { get; set; }
        [Display(Name = "Docente Coordinador")]
        public string CoordinatorTeacherId { get; set; }
        [Display(Name = "Unidades")]
        public Guid CourseComponentId { get; set; }

        //

        public Guid CourseId { get; set; }
        public Guid TermId { get; set; }
        public bool HasEvaluations { get; set; }
        public string TermName { get; set; }
        public string CourseCode { get; set; }
        public string CourseName { get; set; }
    }
}
