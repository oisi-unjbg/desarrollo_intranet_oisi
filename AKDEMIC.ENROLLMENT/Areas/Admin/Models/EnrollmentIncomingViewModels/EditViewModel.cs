using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentIncomingViewModels
{
    public class EditViewModel
    {
        public Guid Id { get; set; }

        public string FullName { get; set; }

        public string StudentCode { get; set; }

        public string Career { get; set; }

        public string Term { get; set; }

        public int AcademicYear { get; set; }

        public int CareerNumber { get; set; }

        public decimal WeightedGrade { get; set; } = 15.6M;

        public decimal MaxCredits { get; set; } = 18;

        [Display(Name = "Observaciones")]
        public string Observations { get; set; }

        [Display(Name = "Archivo adjunto")]
        public IFormFile File { get; set; }

        public bool HasEnrolledCourses { get; set; }

        public bool HasStudentInformation { get; set; } //Ficha Socioeconomica
        public Guid? StudentInformationId { get; set; } = null;
        public bool HasMedicalInformation { get; set; } //Ficha Medica

        public string Picture { get; set; }
        public string Dni { get; set; }
        public string AcademicProgram { get; set; }
        public string PicturePostulant { get; set; }
        public string PictureControl { get; set; }
    }
}
