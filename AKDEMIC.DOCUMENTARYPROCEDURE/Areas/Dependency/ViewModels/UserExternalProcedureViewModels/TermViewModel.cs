using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.UserExternalProcedureViewModels
{
    public class TermViewModel
    {
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }
        public int Year { get; set; }
        public int Number { get; set; }
        public decimal MinGrade { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public DateTime EnrollmentStartDate { get; set; }
        public DateTime EnrollmentEndDate { get; set; }
        public DateTime ClassStartDate { get; set; }
        public DateTime ClassEndDate { get; set; }
        public int Status { get; set; }
    }
}
