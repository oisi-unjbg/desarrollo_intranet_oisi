using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Payroll;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Interfaces;
using AKDEMIC.SERVICE.Services.Payroll.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Payroll.Implementations
{
    public class WorkerPermitRequestService : IWorkerPermitRequestService
    {
        private readonly IWorkerPermitRequestRepository _workerPermitRequestRepository;
        public WorkerPermitRequestService(IWorkerPermitRequestRepository workerPermitRequestRepository)
        {
            _workerPermitRequestRepository = workerPermitRequestRepository;
        }
        public Task Delete(WorkerPermitRequest workerPermitRequest)
            => _workerPermitRequestRepository.Delete(workerPermitRequest);

        public Task<WorkerPermitRequest> Get(Guid id)
            => _workerPermitRequestRepository.Get(id);

        public Task<IEnumerable<WorkerPermitRequest>> GetAll()
            => _workerPermitRequestRepository.GetAll();

        public Task<DataTablesStructs.ReturnedData<object>> GetAllPermitByUserRequestDatatable(DataTablesStructs.SentParameters sentParameters, string userId, int? type = null, int? state = null, string searchValue = null)
            => _workerPermitRequestRepository.GetAllPermitByUserRequestDatatable(sentParameters, userId, type, state, searchValue);

        public Task<DataTablesStructs.ReturnedData<object>> GetAllPermitRequestDatatable(DataTablesStructs.SentParameters sentParameters, int? type = null, int? state = null, string searchValue = null)
            => _workerPermitRequestRepository.GetAllPermitRequestDatatable(sentParameters, type, state, searchValue);

        public Task Insert(WorkerPermitRequest workerPermitRequest)
            => _workerPermitRequestRepository.Insert(workerPermitRequest);

        public Task Update(WorkerPermitRequest workerPermitRequest)
            => _workerPermitRequestRepository.Update(workerPermitRequest);
    }
}
