using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseRecognitionViewModels
{
    public class CourseRecognitionViewModel
    {
        public Guid Id { get; set; }

        [Display(Name = "Fecha de emisión", Prompt = "Fecha de emisión")]
        public string ResolutionDate { get; set; }
        [Display(Name = "Resolución", Prompt = "N° resolución")]
        public string Resolution { get; set; }

        [Display(Name = "Archivo PDF")]
        public string ResolutionPath { get; set; }

        public string Comment { get; set; }

        public IFormFile ResolutionFile { get; set; }

        public List<CourseDetailViewModel> Courses { get; set; }

        public Guid StudentId { get; set; }
        
        //public List<Guid> Courses { get; set; } 
    }
}
