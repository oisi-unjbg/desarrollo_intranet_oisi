using System.Collections.Generic;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Doctor.Models.WeekMedicalAppointmentViewModels
{
    public class MedicalHistoryViewModel
    {
        public WeekMedicalAppointmentViewModel Header { get; set; }
        public List<WeekMedicalAppointmentViewModel> Details { get; set; }
    }
}
