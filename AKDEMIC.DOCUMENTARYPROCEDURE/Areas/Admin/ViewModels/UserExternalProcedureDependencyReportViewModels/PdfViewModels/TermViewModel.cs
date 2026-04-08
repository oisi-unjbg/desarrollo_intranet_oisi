using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UserExternalProcedureDependencyReportViewModels.PdfViewModels
{
    public class TermViewModel
    {
        public Guid Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; }

        [Required]
        public int Number { get; set; }

        [Required]
        public decimal MinGrade { get; set; }

        [Required]
        public int Year { get; set; }

        [Required]
        public float AbsencePercentage { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime ClassEndDate { get; set; }
        public DateTime ClassStartDate { get; set; }
        public DateTime EnrollmentEndDate { get; set; }
        public DateTime EnrollmentStartDate { get; set; }
        public DateTime PreEnrollmentEndDate { get; set; }
        public DateTime PreEnrollmentStartDate { get; set; }
        public DateTime ResolutionDate { get; set; }
        public int Status { get; set; } = 0;

        [Required]
        [StringLength(50)]
        public string ResolutionNumber { get; set; }

        [StringLength(500)]
        public string ResolutionFile { get; set; }
    }
}
