using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Payroll;
using AKDEMIC.REPOSITORY.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Payroll.Interfaces
{
    public interface IWorkerBeneficiaryRepository:IRepository<WorkerBeneficiary>
    {
        Task<DataTablesStructs.ReturnedData<object>> GetAllByWorkerDatatable(DataTablesStructs.SentParameters sentParameters, Guid workerId, string searchValue = null);
    }
}
