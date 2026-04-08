using Microsoft.AspNetCore.Http;
using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Coodinator.ViewModels.ExtemporaneousEnrollmentViewModels
{
    public class EditViewModel
    {
        public Guid Id { get; set; }

        public string FullName { get; set; }

        public string StudentCode { get; set; }

        public string Career { get; set; }

        public string Term { get; set; }

        public int AcademicYear { get; set; }

        public decimal WeightedGrade { get; set; } = 15.6M;

        public decimal MaxCredits { get; set; } = 18;

        [Display(Name = "Observaciones")]
        public string Observations { get; set; }

        [Display(Name = "Archivo adjunto")]
        public IFormFile File { get; set; }

        public bool HasEnrolledCourses { get; set; }

        public string Picture { get; set; }
    }
}
