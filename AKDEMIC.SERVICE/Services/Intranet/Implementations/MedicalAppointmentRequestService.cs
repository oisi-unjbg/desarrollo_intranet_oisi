using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Templates.MedicalAppointmentRequest;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Intranet.Implementations
{
    public class MedicalAppointmentRequestService : IMedicalAppointmentRequestService
    {
        private readonly IMedicalAppointmentRequestRepository _medicalAppointmentRequestRepository;

        public MedicalAppointmentRequestService(IMedicalAppointmentRequestRepository medicalAppointmentRequestRepository)
        {
            _medicalAppointmentRequestRepository = medicalAppointmentRequestRepository;
        }

        public Task Delete(MedicalAppointmentRequest medicalAppointmentRequest)
            => _medicalAppointmentRequestRepository.Delete(medicalAppointmentRequest);

        public Task<MedicalAppointmentRequest> Get(Guid id)
            => _medicalAppointmentRequestRepository.Get(id);
        public Task<MedicalAppointmentRequestTemplate> GetInformation(Guid id)
            => _medicalAppointmentRequestRepository.GetInformation(id);

        public Task<IEnumerable<MedicalAppointmentRequest>> GetAll()
            => _medicalAppointmentRequestRepository.GetAll();

        public Task<DataTablesStructs.ReturnedData<object>> GetAllByUserDatatable(DataTablesStructs.SentParameters sentParameters, string userId, int? state, string searchValue = null)
            => _medicalAppointmentRequestRepository.GetAllByUserDatatable(sentParameters, userId, state, searchValue);

        public Task<DataTablesStructs.ReturnedData<object>> GetAllByDoctorDatatable(DataTablesStructs.SentParameters sentParameters, string doctorId, int? state, string searchValue = null)
            => _medicalAppointmentRequestRepository.GetAllByDoctorDatatable(sentParameters, doctorId, state, searchValue);

        public Task<bool> IsValidDoctor(string userId)
            => _medicalAppointmentRequestRepository.IsValidDoctor(userId);
        public Task<bool> StudentCrossClass(string userId, DateTime startDate, DateTime endDate)
            => _medicalAppointmentRequestRepository.StudentCrossClass(userId, startDate, endDate);
        public Task<bool> DoctorCrossMedicalAppointment(string doctorId, DateTime startDate, DateTime endDate)
            => _medicalAppointmentRequestRepository.DoctorCrossMedicalAppointment(doctorId, startDate, endDate);
        public Task<bool> DoctorCrossMedicalAppointmentRequest(string doctorId, DateTime startDate, DateTime endDate, Guid? id = null)
            => _medicalAppointmentRequestRepository.DoctorCrossMedicalAppointmentRequest(doctorId, startDate, endDate, id);
        public Task<bool> UserCrossMedicalAppointment(string userId, DateTime startDate, DateTime endDate)
            => _medicalAppointmentRequestRepository.UserCrossMedicalAppointment(userId, startDate, endDate);
        public Task<bool> UserCrossMedicalAppointmentRequest(string userId, DateTime startDate, DateTime endDate, Guid? id = null)
            => _medicalAppointmentRequestRepository.UserCrossMedicalAppointmentRequest(userId, startDate, endDate, id);

        public Task Insert(MedicalAppointmentRequest medicalAppointmentRequest)
            => _medicalAppointmentRequestRepository.Insert(medicalAppointmentRequest);

        public Task Update(MedicalAppointmentRequest medicalAppointmentRequest)
            => _medicalAppointmentRequestRepository.Update(medicalAppointmentRequest);
    }
}
