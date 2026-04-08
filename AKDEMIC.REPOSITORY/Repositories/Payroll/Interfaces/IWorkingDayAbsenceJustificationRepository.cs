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
    public interface IWorkingDayAbsenceJustificationRepository : IRepository<WorkingDayAbsenceJustification>
    {
        Task<IEnumerable<WorkingDayAbsenceJustification>> GetByJustificationAll(Guid workerAbsenceJustificationId);
        Task<DataTablesStructs.ReturnedData<object>> GetAllWorkingDayAbsenceJustificationsDatatable(DataTablesStructs.SentParameters sentParameters, Guid workerAbsenceJustificationId);
        Task DeleteAllByWorkerAbsenceJustificationId(Guid workerAbsenceJustificationId);
        Task<List<WorkingDayAbsenceJustification>> GetById(Guid workerAbsenceJustificationId);
    }
}
