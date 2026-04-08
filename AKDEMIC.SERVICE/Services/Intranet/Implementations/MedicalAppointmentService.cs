using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Intranet.Implementations
{
    public class MedicalAppointmentService : IMedicalAppointmentService
    {
        private readonly IMedicalAppointmentRepository _medicalAppointmentRepository;
        public MedicalAppointmentService(IMedicalAppointmentRepository medicalAppointmentRepository)
        {
            _medicalAppointmentRepository = medicalAppointmentRepository;
        }

        public Task<MedicalAppointment> Add(MedicalAppointment medicalAppointment)
            => _medicalAppointmentRepository.Add(medicalAppointment);

        public Task Delete(MedicalAppointment medicalAppointment)
            => _medicalAppointmentRepository.Delete(medicalAppointment);

        public Task<MedicalAppointment> Get(Guid id)
            => _medicalAppointmentRepository.Get(id);

        public Task<IEnumerable<MedicalAppointment>> GetAll()
            => _medicalAppointmentRepository.GetAll();

        public Task<DataTablesStructs.ReturnedData<object>> GetAllByUserDatatable(DataTablesStructs.SentParameters sentParameters, string userId, string searchValue = null)
            => _medicalAppointmentRepository.GetAllByUserDatatable(sentParameters, userId, searchValue);

        public Task Insert(MedicalAppointment medicalAppointment)
            => _medicalAppointmentRepository.Insert(medicalAppointment);

        public Task Update(MedicalAppointment medicalAppointment)
            => _medicalAppointmentRepository.Update(medicalAppointment);
    }
}
