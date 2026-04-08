using Microsoft.AspNetCore.Http;
using System;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.DirectedCourseEnrollmentViewModels
{
    public class StudentSectionViewModel
    {
        public Guid CourseId { get; set; }

        public Guid StudentId { get; set; }

        public IFormFile ResolutionFile { get; set; }

        public string Resolution { get; set; }
    }
}
