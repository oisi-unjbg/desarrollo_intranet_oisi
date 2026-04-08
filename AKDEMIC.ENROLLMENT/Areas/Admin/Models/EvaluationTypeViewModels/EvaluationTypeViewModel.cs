using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.EvaluationTypeViewModels
{
    public class EvaluationTypeViewModel
    {
        public Guid Id { get; set; }

        [Required]
        public string Name { get; set; }
        public bool Enabled { get; set; }
    }
}
