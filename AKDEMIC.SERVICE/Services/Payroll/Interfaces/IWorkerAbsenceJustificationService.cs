using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Payroll.Interfaces
{
    public interface IWorkerAbsenceJustificationService
    {
        Task<WorkerAbsenceJustification> Get(Guid id);
        Task<IEnumerable<WorkerAbsenceJustification>> GetAll();
        Task Add(WorkerAbsenceJustification workerAbsenceJustification);
        Task Insert(WorkerAbsenceJustification workerAbsenceJustification);
        Task Update(WorkerAbsenceJustification workerAbsenceJustification);
        Task Delete(WorkerAbsenceJustification workerAbsenceJustification);
        Task<DataTablesStructs.ReturnedData<object>> GetAllWorkerAbsenceJustificationsDatatable(DataTablesStructs.SentParameters sentParameters, int state, string searchValue = null);
        Task<DataTablesStructs.ReturnedData<object>> GetAllWorkerAbsenceJustificationsByUserIdDatatable(DataTablesStructs.SentParameters sentParameters, string userId , int state, string searchValue = null);
    }
}
