using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Models.SimulationExamViewModels
{
    public class SimulationExamViewModel
    {
        public Guid Id { get; set; }
        public Guid FacultyId { get; set; }

        [Required]
        public string Code { get; set; }

        [Required]
        public string Name { get; set; }

        public FacultyViewModel FacultyViewModel { get; set; }
    }
}
