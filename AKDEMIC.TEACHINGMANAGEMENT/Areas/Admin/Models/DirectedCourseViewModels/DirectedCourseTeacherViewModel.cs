using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.DirectedCourseViewModels
{
    public class DirectedCourseTeacherViewModel
    {
        public Guid Id { get; set; }
        public string TeacherId{ get; set; }
        public string ResolutionNumber { get; set; }
        public IFormFile ResolutionFile { get; set; }
    }
}
