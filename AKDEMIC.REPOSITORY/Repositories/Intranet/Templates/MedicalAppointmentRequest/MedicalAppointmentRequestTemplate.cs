using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.MedicalAppointmentRequest
{
    public class MedicalAppointmentRequestTemplate
    {
        public Guid Id { get; set; }
        public string DoctorId { get; set; }
        public string DoctorFullName { get; set; }
        public string UserId { get; set; } //Paciente
        public string UserUserName { get; set; }
        public string UserFullName { get; set; }
        public DateTime StartTimeMedicalCare { get; set; }
        public DateTime EndTimeMedicalCare { get; set; }
        public int State { get; set; } // AKDEMIC.CORE.Helpers.ConstantHelpers.MEDICALAPPOINTMENTREQUEST.STATE.VALUES
        public Guid? MedicalAppointmentId { get; set; }
    }
}
