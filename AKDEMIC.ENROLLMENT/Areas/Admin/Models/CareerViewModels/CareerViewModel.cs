using System;
using System.ComponentModel.DataAnnotations;
using AKDEMIC.ENTITIES.Models.Enrollment;
using Microsoft.AspNetCore.Http;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.CareerViewModels
{
    public class CareerViewModel
    {
        public Guid Id { get; set; }

        public Guid FacultyId { get; set; }

        //[Required]
        public string Code { get; set; }

        [Required]
        public string Name { get; set; }

        public int Status { get; set; }
        public Faculty Faculty { get; set; }
        public string GraduateProfile { get; set; }
        public string GeneralInformation { get; set; }
        public string Comments { get; set; }

        [Required]
        [Display(Name = "Resolución decanal")]
        public string DecanalResolution { get; set; }

        [Display(Name = "Archivo adjunto")]
        public IFormFile DecanalResolutionFile { get; set; }

        [Required]
        [Display(Name = "Resolución rectoral")]
        public string RectoralResolution { get; set; }

        [Display(Name = "Archivo adjunto")]
        public IFormFile RectoralResolutionFile { get; set; }
    }
}
