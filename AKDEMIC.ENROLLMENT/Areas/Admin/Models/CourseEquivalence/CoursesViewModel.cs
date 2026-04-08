using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseEquivalence
{
    public class CoursesViewModel
    {
        public Guid CurriculumId { get; set; }
        public string Career { get; set; }
        public string Faculty { get; set; }
        public bool NewCurriculumIsNew { get; set; }
        public bool NewCurriculumIsActive { get; set; }
        public Guid NewCurriculumTermId { get; set; }
        public string NewCurriculumTerm { get; set; }
        public bool OldCurriculumIsActive { get; set; }
        public string OldCurriculumTerm { get; set; }
        [Display(Name = "Resolución", Prompt = "N° resolución")]
        public string Resolution { get; set; }
        [Display(Name = "Fecha de emisión", Prompt = "Fecha de emisión")]
        public string ResolutionDate { get; set; }
        [Display(Name = "Archivo PDF")]
        public IFormFile ResolutionFile { get; set; }
    }
    public class CoursesPdfViewModel: CoursesViewModel
    {
        public string Logo { get; set; }
        public string SuperiorText { get; set; }
        public string HeaderText { get; set; }
        public string SubheaderText { get; set; }

        public List<CourseViewModel> List { get; set; }
        public string AcademicProgram { get; set; }
    }
}
