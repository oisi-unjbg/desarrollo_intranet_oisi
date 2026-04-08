using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.MedicalAppointmentRequest;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Intranet.Interfaces
{
    public interface IMedicalAppointmentRequestService
    {
        Task<MedicalAppointmentRequest> Get(Guid id);
        Task<MedicalAppointmentRequestTemplate> GetInformation(Guid id);
        Task<IEnumerable<MedicalAppointmentRequest>> GetAll();
        Task Insert(MedicalAppointmentRequest medicalAppointmentRequest);
        Task Update(MedicalAppointmentRequest medicalAppointmentRequest);
        Task Delete(MedicalAppointmentRequest medicalAppointmentRequest);
        Task<bool> IsValidDoctor(string userId);
        Task<bool> StudentCrossClass(string userId, DateTime startDate, DateTime endDate);
        Task<bool> DoctorCrossMedicalAppointment(string doctorId, DateTime startDate, DateTime endDate);
        Task<bool> DoctorCrossMedicalAppointmentRequest(string doctorId, DateTime startDate, DateTime endDate, Guid? id = null);

        Task<bool> UserCrossMedicalAppointment(string userId, DateTime startDate, DateTime endDate);
        Task<bool> UserCrossMedicalAppointmentRequest(string userId, DateTime startDate, DateTime endDate, Guid? id = null);
        Task<DataTablesStructs.ReturnedData<object>> GetAllByUserDatatable(DataTablesStructs.SentParameters sentParameters,string userId,int? state, string searchValue = null);
        Task<DataTablesStructs.ReturnedData<object>> GetAllByDoctorDatatable(DataTablesStructs.SentParameters sentParameters, string doctorId, int? state, string searchValue = null);
    }
}
