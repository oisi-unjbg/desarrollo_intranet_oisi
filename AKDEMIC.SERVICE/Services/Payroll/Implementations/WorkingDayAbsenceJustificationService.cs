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
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.SERVICE.Services.Payroll.Implementations
{
    public class WorkingDayAbsenceJustificationService : IWorkingDayAbsenceJustificationService
    {
        private readonly IWorkingDayAbsenceJustificationRepository _workingDayAbsenceJustificationRepository;
        public WorkingDayAbsenceJustificationService(IWorkingDayAbsenceJustificationRepository workingDayAbsenceJustificationRepository)
        {
            _workingDayAbsenceJustificationRepository = workingDayAbsenceJustificationRepository;
        }

        public async Task Delete(WorkingDayAbsenceJustification workingDayAbsenceJustification)
            => await _workingDayAbsenceJustificationRepository.Delete(workingDayAbsenceJustification);

        public async Task<WorkingDayAbsenceJustification> Get(Guid id)
            => await _workingDayAbsenceJustificationRepository.Get(id);

        public async Task<IEnumerable<WorkingDayAbsenceJustification>> GetAll()
            => await _workingDayAbsenceJustificationRepository.GetAll();

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllWorkingDayAbsenceJustificationsDatatable(DataTablesStructs.SentParameters sentParameters, Guid workerAbsenceJustificationId)
            => await _workingDayAbsenceJustificationRepository.GetAllWorkingDayAbsenceJustificationsDatatable(sentParameters, workerAbsenceJustificationId);


        public async Task Add(WorkingDayAbsenceJustification workingDayAbsenceJustification)
            => await _workingDayAbsenceJustificationRepository.Add(workingDayAbsenceJustification);

        public async Task Insert(WorkingDayAbsenceJustification workingDayAbsenceJustification)
            => await _workingDayAbsenceJustificationRepository.Insert(workingDayAbsenceJustification);

        public async Task Update(WorkingDayAbsenceJustification workingDayAbsenceJustification)
            => await _workingDayAbsenceJustificationRepository.Update(workingDayAbsenceJustification);

        public async Task DeleteAllByWorkerAbsenceJustificationId(Guid workerAbsenceJustificationId)
            => await _workingDayAbsenceJustificationRepository.DeleteAllByWorkerAbsenceJustificationId(workerAbsenceJustificationId);
        public async Task<List<WorkingDayAbsenceJustification>> GetById(Guid workerAbsenceJustificationId)
            => await _workingDayAbsenceJustificationRepository.GetById(workerAbsenceJustificationId);

        public Task DeleteRange(IEnumerable<WorkingDayAbsenceJustification> workingDayAbsenceJustifications)
            => _workingDayAbsenceJustificationRepository.DeleteRange(workingDayAbsenceJustifications);

        public Task<IEnumerable<WorkingDayAbsenceJustification>> GetByJustificationAll(Guid workerAbsenceJustificationId)
            => _workingDayAbsenceJustificationRepository.GetByJustificationAll(workerAbsenceJustificationId);
    }
}
