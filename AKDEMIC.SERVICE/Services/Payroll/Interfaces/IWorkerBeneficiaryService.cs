using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Payroll.Interfaces
{
    public interface IWorkerBeneficiaryService
    {
        Task<WorkerBeneficiary> Get(Guid id);
        Task<IEnumerable<WorkerBeneficiary>> GetAll();
        Task Insert(WorkerBeneficiary workerBeneficiary);
        Task Update(WorkerBeneficiary workerBeneficiary);
        Task Delete(WorkerBeneficiary workerBeneficiary);

        Task<DataTablesStructs.ReturnedData<object>> GetAllByWorkerDatatable(DataTablesStructs.SentParameters sentParameters, Guid workerId, string searchValue = null);
    }
}
