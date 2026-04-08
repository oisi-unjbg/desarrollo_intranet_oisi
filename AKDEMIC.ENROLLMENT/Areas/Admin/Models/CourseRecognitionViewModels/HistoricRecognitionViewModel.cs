using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseRecognitionViewModels
{
    public class HistoricRecognitionViewModel
    {
        public Guid Id { get; set; }

        public string Comment { get; set; }

        [Display(Name = "Fecha de Emisión", Prompt = "N° resolución")]
        public string ResolutionDate { get; set; }

        [Display(Name = "Resolución", Prompt = "N° resolución")]
        public string ResolutionNumber { get; set; }

        [Display(Name = "Archivo PDF")]
        public string ResolutionPath { get; set; }

        //public List<Guid> Courses { get; set; }

        public string Term { get; set; }

        public int AcademicYear { get; set; }

        public string Code { get; set; }

        public string FullName { get; set; }

        public string Career { get; set; }

        public string CurriculumCode { get; set; }

        public string Faculty { get; set; }

        public bool HasHistory { get; set; }
    }
}
