using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.SyllabusViewModel
{
    public class AttachSolicitudeViewModel
    {
        public Guid TermId { get; set; }
        public Guid CourseId { get; set; }
        public Guid CurriculumId { get; set; }
        public Guid SyllabusRequestId { get; set; }

        [Display(Name = "Sílabo")]
        public IFormFile File { get; set; }
    }
}
