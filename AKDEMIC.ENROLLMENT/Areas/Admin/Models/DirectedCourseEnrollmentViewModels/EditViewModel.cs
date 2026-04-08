using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.DirectedCourseEnrollmentViewModels
{
    public class EditViewModel
    {
        public string Career { get; set; }

        public string Course { get; set; }

        public string AcademicProgram { get; set; }

        public string Curriculum { get; set; }

        public string Cycle { get; set; }

        public Guid CourseId { get; set; }

        //[Required]
        //public List<Guid> Students { get; set; } = new List<Guid>();

        //[Required]
        public IFormFile ResolutionFile { get; set; }

        //[Required]
        public string Resolution { get; set; }
    }
}
