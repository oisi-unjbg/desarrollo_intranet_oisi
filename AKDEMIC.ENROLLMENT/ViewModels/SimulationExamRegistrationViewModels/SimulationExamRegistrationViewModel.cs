using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace AKDEMIC.ENROLLMENT.ViewModels.SimulationExamRegistrationViewModels
{
    public class SimulationExamRegistrationViewModel
    {
        public Guid Id { get; set; }
        public Guid CareerId { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid DistrictId { get; set; }
        public Guid ProvinceId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string PaternalSurname { get; set; }

        [Required]
        public string MaternalSurname { get; set; }

        [Required]
        [StringLength(8)]
        public string DNI { get; set; }

        [Required]
        public string Address { get; set; }

        [Required]
        public string School { get; set; }

        [Phone]
        public string Phone { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public byte Sex { get; set; } = 1;

        [Required]
        public byte EducationLevel { get; set; } = 1;

        [Required]
        public DateTime BirthDate { get; set; }

        public CareerViewModel CareerViewModel { get; set; }

        public Dictionary<int, string> EducationLevels { get; set; }
        public Dictionary<int, string> Sexes { get; set; }
    }
}
