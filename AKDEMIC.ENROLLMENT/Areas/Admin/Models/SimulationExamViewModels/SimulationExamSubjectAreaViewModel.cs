using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.SimulationExamViewModels
{
    public class SimulationExamSubjectAreaViewModel
    {
        public Guid Id { get; set; }
        public Guid SimulationExamId { get; set; }
        public Guid SimulationSubjectAreaId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Questions { get; set; }
    }
}
