using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Payroll.Interfaces
{
    public interface IWorkerPermitRequestService
    {
        Task<WorkerPermitRequest> Get(Guid id);
        Task<IEnumerable<WorkerPermitRequest>> GetAll();
        Task Insert(WorkerPermitRequest workerPermitRequest);
        Task Update(WorkerPermitRequest workerPermitRequest);
        Task Delete(WorkerPermitRequest workerPermitRequest);

        Task<DataTablesStructs.ReturnedData<object>> GetAllPermitRequestDatatable(DataTablesStructs.SentParameters sentParameters, int? type = null, int? state = null, string searchValue = null);
        Task<DataTablesStructs.ReturnedData<object>> GetAllPermitByUserRequestDatatable(DataTablesStructs.SentParameters sentParameters, string userId, int? type = null, int? state = null, string searchValue = null);
    }
}
