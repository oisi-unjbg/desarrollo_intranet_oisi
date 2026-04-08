using System;

namespace AKDEMIC.INTRANET.Areas.Student.Models.MedicalAppointmentRequestViewModels
{
    public class MedicalAppointmentRequestViewModel
    {
        public string DoctorId { get; set; }
        public string StartTimeMedicalCare { get; set; }
        public int State { get; set; } // AKDEMIC.CORE.Helpers.ConstantHelpers.MEDICALAPPOINTMENTREQUEST.STATE.VALUES
        public Guid? MedicalAppointmentId { get; set; }
    }

    public class MedicalAppointmentRequestEditViewModel: MedicalAppointmentRequestViewModel
    {
        public Guid Id { get; set; }
    }
}
