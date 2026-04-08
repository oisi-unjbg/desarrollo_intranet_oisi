using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentViewModels
{
    public class EditViewModel
    {
        public Guid Id { get; set; }

        public string FullName { get; set; }

        public string StudentCode { get; set; }

        public string Career { get; set; }
        public string AcademicProgram { get; set; }
        public string LastTerm { get; set; }
        public string Status { get; set; }
        public string Condition { get; set; }

        public Guid CurriculumId { get; set; }
        public string Curriculum { get; set; }

        public string Term { get; set; }
        public Guid? TermId { get; set; }

        public int AcademicYear { get; set; }

        public decimal WeightedGrade { get; set; } = 15.6M;

        public decimal MaxCredits { get; set; } = 18;

        [Display(Name = "Observaciones")]
        public string Observations { get; set; }

        [Display(Name = "Archivo adjunto")]
        public IFormFile File { get; set; }

        public bool HasEnrolledCourses { get; set; }
        public bool HasTryLimitExceeded { get; set; }
        public bool EnrollmentPeriodFinished { get; set; }

        public bool IsLockedOut { get; set; }
        public bool ShowProforma { get; set; }

        public bool HasReservation { get; set; }

        public bool IsSanctioned { get; set; }
        public bool IsResigned { get; set; }

        public string Picture { get; set; }

        public List<SelectListItem> Terms { get; set; }

        public decimal ApprovedCredits { get; set; }

        public int CareerNumber { get; set; }
    }
}
