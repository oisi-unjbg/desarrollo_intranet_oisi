using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.REPOSITORY.Repositories.Scale.Implementations;
using AKDEMIC.REPOSITORY.Repositories.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Scale.Implementations
{
    public class PrivateManagementPensionFundHistoryService : IPrivateManagementPensionFundHistoryService
    {
        private readonly IPrivateManagementPensionFundHistoryRepository _privateManagementPensionFundHistoryRepository;

        public PrivateManagementPensionFundHistoryService(IPrivateManagementPensionFundHistoryRepository privateManagementPensionFundHistoryRepository)
        {
            _privateManagementPensionFundHistoryRepository = privateManagementPensionFundHistoryRepository;
        }

        public Task<bool> AnyByName(Guid afp, string term, Guid? id = null)
            => _privateManagementPensionFundHistoryRepository.AnyByName(afp, term, id);
        public async Task Delete(PrivateManagementPensionFundHistory privateManagementPensionFundHistory)
            => await _privateManagementPensionFundHistoryRepository.Delete(privateManagementPensionFundHistory);

        public async Task<PrivateManagementPensionFundHistory> Get(Guid id)
            => await _privateManagementPensionFundHistoryRepository.Get(id);

        public async Task<IEnumerable<PrivateManagementPensionFundHistory>> GetAll()
            => await _privateManagementPensionFundHistoryRepository.GetAll();

        public async Task<DataTablesStructs.ReturnedData<object>> GetPayrollPrivateManagementPensionHistoryDatatable(DataTablesStructs.SentParameters sentParameters, string termCode ,string searchValue = null)
            => await _privateManagementPensionFundHistoryRepository.GetPayrollPrivateManagementPensionHistoryDatatable(sentParameters, termCode ,searchValue);

        public async Task Insert(PrivateManagementPensionFundHistory PrivateManagementPensionFundHistory)
            => await _privateManagementPensionFundHistoryRepository.Insert(PrivateManagementPensionFundHistory);

        public async Task Update(PrivateManagementPensionFundHistory PrivateManagementPensionFundHistory)
            => await _privateManagementPensionFundHistoryRepository.Update(PrivateManagementPensionFundHistory);
    }
}
