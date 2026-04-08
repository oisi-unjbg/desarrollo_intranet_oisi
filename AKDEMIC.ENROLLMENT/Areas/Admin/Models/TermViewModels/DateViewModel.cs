using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.TermViewModels
{
    public class DateViewModel
    {
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public bool IsRange { get; set; }

        [Required]
        public string StartDate { get; set; }

        public string EndDate { get; set; }

        public Guid? Procedure { get; set; }

        [Required]
        public Guid Term { get; set; }
    }
}
