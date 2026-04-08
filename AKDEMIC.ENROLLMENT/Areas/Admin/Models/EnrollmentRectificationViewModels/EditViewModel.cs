using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentRectificationViewModels
{
    public class EditViewModel
    {
        public Guid Id { get; set; }

        public Guid CurriculumId { get; set; }

        public string FullName { get; set; }

        public string StudentCode { get; set; }

        public string Career { get; set; }

        public string AcademicProgram { get; set; }

        public string Term { get; set; }

        public int AcademicYear { get; set; }

        public decimal WeightedGrade { get; set; } = 15.6M;

        public decimal MaxCredits { get; set; } = 18;

        public string Curriculum { get; set; }

        [Display(Name = "Observaciones")]
        public string Observations { get; set; }

        [Display(Name = "Archivo adjunto")]
        public IFormFile File { get; set; }

        public bool RectificationAvailable { get; set; }

        public bool IsCustomEnrollment { get; set; }

        public bool HasPendingChanges { get; set; }

        public decimal ApprovedCredits { get; set; }

        public int CareerNumber { get; set; }
    }
}
