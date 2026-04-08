using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Doctor.Models.HistorialDoctorViewModels
{
    public class HistoricalDoctorPdfViewModel
    {
        public string Career { get; set; }
        public string Term { get; set; }
        public int UserType { get; set; }
        public string AcademicDepartment { get; set; }
        public string UserFullName { get; set; }
        public string Doctor { get; set; }
        public string Specialty { get; set; }
        public string Date { get; set; }
        public string Role { get; set; }
        public string AttendSpecialty { get; set; }
        public string PersonSpecialty { get; set; }
        public string YearInformation { get; set; }
    }
}
