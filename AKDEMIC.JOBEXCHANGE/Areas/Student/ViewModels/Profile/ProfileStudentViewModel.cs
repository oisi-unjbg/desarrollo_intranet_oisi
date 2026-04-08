using AKDEMIC.ENTITIES.Models.Degree;
using System.Collections.Generic;

namespace AKDEMIC.JOBEXCHANGE.Areas.Student.ViewModels.Profile
{
    public class ProfileStudentViewModel
    {
        public List<RegistryPattern> LstRegistryPatterns { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string UniversityName { get; set; }
        public string ImagePath { get; set; }
        public string Career { get; set; }
        public string DNI { get; set; }
        public string Birthday { get; set; }
        public string Phone { get; set; }
        public string CivilStatus { get; set; }
        public string Sex { get; set; }
        public string Address { get; set; }
        public string Email { get; set; }
        public byte CivilStatusByte { get; set; }

    }
}
