using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Doctor.Models.HistoricalDoctorViewModels
{
    public class AppointmentRefferedViewModel
    {
        public Guid Id { get; set; }
        public string Observation { get; set; }
        public string UserSpecialtiesId { get; set; }
    }
}
