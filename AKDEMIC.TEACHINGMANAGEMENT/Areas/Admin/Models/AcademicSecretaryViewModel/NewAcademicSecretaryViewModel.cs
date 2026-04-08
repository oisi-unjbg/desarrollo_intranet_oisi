using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Models.AcademicSecretaryViewModel
{
    public class NewAcademicSecretaryViewModel
    {
        public Guid Id { get; set; }
        [Required]
        public Guid TeacherId { get; set; }
        [Required]
        public Guid FacultyId { get; set; }
    }
}
