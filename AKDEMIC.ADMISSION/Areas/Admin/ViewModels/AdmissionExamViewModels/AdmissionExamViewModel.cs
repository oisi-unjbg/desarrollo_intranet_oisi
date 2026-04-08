using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ADMISSION.Areas.Admin.ViewModels.AdmissionExamViewModels
{
    public class AdmissionExamViewModel
    {
        public Guid Id { get; set; }

        [Required]
        public string Code { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string Date { get; set; }

        [Required]
        public decimal MinimumScore { get; set; }

        [Required]
        public int Weight { get; set; }

        public bool IsPrincipal { get; set; }

        public List<Guid> ApplicationTerms { get; set; } = new List<Guid>() { };

        public bool AllowChannelSelection { get; set; }
        public List<Guid> Channels { get; set; } = new List<Guid> { };
    }
}
