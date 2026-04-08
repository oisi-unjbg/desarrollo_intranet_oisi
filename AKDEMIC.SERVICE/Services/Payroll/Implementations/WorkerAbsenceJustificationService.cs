using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Payroll;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Interfaces;
using AKDEMIC.SERVICE.Services.Payroll.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Payroll.Implementations
{
    public class WorkerAbsenceJustificationService : IWorkerAbsenceJustificationService
    {
        private readonly IWorkerAbsenceJustificationRepository _workerAbsenceJustificationRepository;
        public WorkerAbsenceJustificationService(IWorkerAbsenceJustificationRepository workerAbsenceJustificationRepository)
        {
            _workerAbsenceJustificationRepository = workerAbsenceJustificationRepository;
        }

        public async Task Delete(WorkerAbsenceJustification workerAbsenceJustification)
            => await _workerAbsenceJustificationRepository.Delete(workerAbsenceJustification);

        public async Task<WorkerAbsenceJustification> Get(Guid id)
            => await _workerAbsenceJustificationRepository.Get(id);

        public async Task<IEnumerable<WorkerAbsenceJustification>> GetAll()
            => await _workerAbsenceJustificationRepository.GetAll();

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllWorkerAbsenceJustificationsDatatable(DataTablesStructs.SentParameters sentParameters, int state, string searchValue = null)
            => await _workerAbsenceJustificationRepository.GetAllWorkerAbsenceJustificationsDatatable(sentParameters, state, searchValue);

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllWorkerAbsenceJustificationsByUserIdDatatable(DataTablesStructs.SentParameters sentParameters, string userId,int state, string searchValue = null)
            => await _workerAbsenceJustificationRepository.GetAllWorkerAbsenceJustificationsByUserIdDatatable(sentParameters, userId , state, searchValue);

        public async Task Add(WorkerAbsenceJustification workerAbsenceJustification)
            => await _workerAbsenceJustificationRepository.Add(workerAbsenceJustification);
        public async Task Insert(WorkerAbsenceJustification workerAbsenceJustification)
            => await _workerAbsenceJustificationRepository.Insert(workerAbsenceJustification);

        public async Task Update(WorkerAbsenceJustification workerAbsenceJustification)
            => await _workerAbsenceJustificationRepository.Update(workerAbsenceJustification);
    }
}
