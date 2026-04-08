using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Payroll.Interfaces
{
    public interface IWorkingDayAbsenceJustificationService
    {
        Task<WorkingDayAbsenceJustification> Get(Guid id);
        Task<IEnumerable<WorkingDayAbsenceJustification>> GetAll();
        Task<IEnumerable<WorkingDayAbsenceJustification>> GetByJustificationAll(Guid workerAbsenceJustificationId);
        Task Add (WorkingDayAbsenceJustification workingDayAbsenceJustification);
        Task Insert(WorkingDayAbsenceJustification workingDayAbsenceJustification);
        Task Update(WorkingDayAbsenceJustification workingDayAbsenceJustification);
        Task Delete(WorkingDayAbsenceJustification workingDayAbsenceJustification);
        Task DeleteRange(IEnumerable<WorkingDayAbsenceJustification> workingDayAbsenceJustifications);
        Task<DataTablesStructs.ReturnedData<object>> GetAllWorkingDayAbsenceJustificationsDatatable(DataTablesStructs.SentParameters sentParameters, Guid workerAbsenceJustificationId);
        Task DeleteAllByWorkerAbsenceJustificationId(Guid workerAbsenceJustificationId);
        Task<List<WorkingDayAbsenceJustification>> GetById(Guid workerAbsenceJustificationId);
    }
}
