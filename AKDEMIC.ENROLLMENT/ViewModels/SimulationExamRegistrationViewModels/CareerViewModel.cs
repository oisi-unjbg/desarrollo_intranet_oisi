using System;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.ViewModels.SimulationExamRegistrationViewModels
{
    public class CareerViewModel
    {
        public Guid Id { get; set; }
        public Guid FacultyId { get; set; }

        [Required]
        public string Name { get; set; }
    }
}
