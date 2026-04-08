using System;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Doctor.Models.WeekMedicalAppointmentViewModels
{

    public class WeekMedicalAppointmentViewModel
    {
        public Guid Id { get; set; }
        public string UserId { get; set; }
        public Guid DoctorId { get; set; }
        public string Fullname { get; set; }
        public int Age { get; set; }
        public string Sex { get; set; }
        public string DNI { get; set; }
        public string UserName { get; set; }
        public string ComeFrom { get; set; }
        public string CurrentAddress { get; set; }
        public string FacultyName { get; set; }
        public int Cycle { get; set; }
        public string Phone { get; set; }
        public string BirthDay { get; set; }
        public string MedicalConsultReason { get; set; }
        public string PersonalHistory { get; set; }
        public string FamilyHistory { get; set; }
        public string Observations { get; set; }
        public string DiagnosticImpression { get; set; }
        public string DateMedicalCare { get; set; } 
        public string StartTimeMedicalCare { get; set; }
        public string EndTimeMedicalCare { get; set; }
    }
    
}
