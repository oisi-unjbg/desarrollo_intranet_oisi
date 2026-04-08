using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.ENTITIES.Models.Payroll;
using AKDEMIC.REPOSITORY.Repositories.JobExchange.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Interfaces;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using AKDEMIC.SERVICE.Services.Payroll.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.JobExchange.Implementations
{
    public class WorkInteractionCommunicationService : IWorkInteractionCommunicationService
    {
        private readonly IWorkInteractionCommunicationRepository _workInteractionCommunicationRepository;

        public WorkInteractionCommunicationService(IWorkInteractionCommunicationRepository workInteractionCommunicationRepository)
        {
            _workInteractionCommunicationRepository = workInteractionCommunicationRepository;
        }


        public async Task Delete(WorkInteractionCommunication workInteractionCommunication)
            => await _workInteractionCommunicationRepository.Delete(workInteractionCommunication);

        public async Task<WorkInteractionCommunication> Get(Guid id)
            => await _workInteractionCommunicationRepository.Get(id);

        public Task<bool> AnyByCareer(Guid careerId, Guid? id = null)
            => _workInteractionCommunicationRepository.AnyByCareer(careerId, id);

        public async Task<IEnumerable<WorkInteractionCommunication>> GetAll()
            => await _workInteractionCommunicationRepository.GetAll();

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllDatatable(DataTablesStructs.SentParameters sentParameters, string searchValue = null)
            => await _workInteractionCommunicationRepository.GetAllDatatable(sentParameters, searchValue);

        public async Task<WorkInteractionCommunication> GetWorkInteractionByCareer(Guid careerId)
            => await _workInteractionCommunicationRepository.GetWorkInteractionByCareer(careerId);


        public async Task Insert(WorkInteractionCommunication workInteractionCommunication)
            => await _workInteractionCommunicationRepository.Insert(workInteractionCommunication);

        public async Task Update(WorkInteractionCommunication workInteractionCommunication)
            => await _workInteractionCommunicationRepository.Update(workInteractionCommunication);
    }
}
