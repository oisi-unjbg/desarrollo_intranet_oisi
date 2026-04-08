using AKDEMIC.ENTITIES.Models.Laurassia;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.LAURASSIA.ViewModels
{
    public class CourseGuidesViewModel
    {
        public IFormFile URL { get; set; }
        [Required(ErrorMessage = "FieldRequiredErroMessage")]
        public string Name { get; set; }
        public Guid CourseId { get; set; }
        public List<CourseGuide> List { get; set; }
    }
}
