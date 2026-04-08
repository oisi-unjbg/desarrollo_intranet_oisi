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
    public interface IWorkerAbsenceJustificationRepository : IRepository<WorkerAbsenceJustification>
    {
        Task<DataTablesStructs.ReturnedData<object>> GetAllWorkerAbsenceJustificationsDatatable(DataTablesStructs.SentParameters sentParameters, int state ,string searchValue = null);

        Task<DataTablesStructs.ReturnedData<object>> GetAllWorkerAbsenceJustificationsByUserIdDatatable(DataTablesStructs.SentParameters sentParameters, string userId , int state, string searchValue = null);
    }
}
