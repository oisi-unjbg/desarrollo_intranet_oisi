using AKDEMIC.ENTITIES.Base.Implementations;
using AKDEMIC.ENTITIES.Base.Interfaces;
using AKDEMIC.ENTITIES.Models.Generals;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.ENTITIES.Models.Intranet
{
    public class MedicalAppointmentRequest : Entity, ITimestamp
    {
        public Guid Id { get; set; }
        public string DoctorId { get; set; }
        public string UserId { get; set; } //Paciente
        public DateTime StartTimeMedicalCare { get; set; }
        public DateTime EndTimeMedicalCare { get; set; }
        public int State { get; set; } // AKDEMIC.CORE.Helpers.ConstantHelpers.MEDICALAPPOINTMENTREQUEST.STATE.VALUES

        [InverseProperty("UserMedicalAppointmentRequests")]
        public ApplicationUser User { get; set; }

        [InverseProperty("DoctorMedicalAppointmentRequests")]
        public ApplicationUser Doctor { get; set; }
        public Guid? MedicalAppointmentId { get; set; }
        public MedicalAppointment MedicalAppointment { get; set; }
    }
}
