using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Payroll;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Interfaces;
using AKDEMIC.SERVICE.Services.Payroll.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Payroll.Implementations
{
    public class WorkerBeneficiaryService : IWorkerBeneficiaryService
    {
        private readonly IWorkerBeneficiaryRepository _workerBeneficiaryRepository;
        public WorkerBeneficiaryService(IWorkerBeneficiaryRepository workerBeneficiaryRepository)
        {
            _workerBeneficiaryRepository = workerBeneficiaryRepository;
        }
        public Task Delete(WorkerBeneficiary workerBeneficiary)
            => _workerBeneficiaryRepository.Delete(workerBeneficiary);

        public Task<WorkerBeneficiary> Get(Guid id)
            => _workerBeneficiaryRepository.Get(id);

        public Task<IEnumerable<WorkerBeneficiary>> GetAll()
            => _workerBeneficiaryRepository.GetAll();

        public Task<DataTablesStructs.ReturnedData<object>> GetAllByWorkerDatatable(DataTablesStructs.SentParameters sentParameters, Guid workerId, string searchValue = null)
            => _workerBeneficiaryRepository.GetAllByWorkerDatatable(sentParameters, workerId, searchValue);

        public Task Insert(WorkerBeneficiary workerBeneficiary)
            => _workerBeneficiaryRepository.Insert(workerBeneficiary);

        public Task Update(WorkerBeneficiary workerBeneficiary)
            => _workerBeneficiaryRepository.Update(workerBeneficiary);
    }
}
