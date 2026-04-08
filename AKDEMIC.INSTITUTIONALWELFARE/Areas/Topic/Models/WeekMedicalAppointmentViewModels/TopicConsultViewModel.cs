using System;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Topic.Models.WeekMedicalAppointmentViewModels
{
    public class TopicConsultViewModel
    {
        public Guid Id { get; set; }

        public string UserId { get; set; }

        public string FullName { get; set; }

        public int Age { get; set; }

        public string DoctorId { get; set; }

        public Guid? ClinicHistoryId { get; set; }

        public string CurrentDate { get; set; }

        public string CurrentTime { get; set; }

        public string ConsultReason { get; set; }

        public string SickTime { get; set; }

        public string Appetite { get; set; }

        public string Thirst { get; set; }

        public string Dream { get; set; }

        public string StateOfMind { get; set; }

        public string Urine { get; set; }

        public string Depositions { get; set; }

        public string VitalSigns { get; set; }

        public decimal Temperature { get; set; }

        public decimal BloodPresure { get; set; }

        public decimal HeartRate { get; set; }

        public decimal BreathingFrequency { get; set; }

        public decimal Weight { get; set; }

        public decimal Size { get; set; }

        public decimal IMC { get; set; }

        public string PhysicalExploration { get; set; }

        public string Diagnosis { get; set; }

        public string Treatment { get; set; }

        public string Evacuation { get; set; }

        public string NextAppointmentDate { get; set; }

        public string HistoricalDate { get; set; }

        public string Description { get; set; }

        public string MedicalIndication { get; set; }

        public bool? ToAdmin { get; set; }
        public string SpeacialtyName { get; set; }

        public bool Attended { get; set; }

        public Guid MedicalDiagnosisId { get; set; }
    }
}
