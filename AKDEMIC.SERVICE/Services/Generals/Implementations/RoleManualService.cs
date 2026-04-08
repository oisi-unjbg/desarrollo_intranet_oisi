using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Generals.Implementations
{
    public class RoleManualService : IRoleManualService
    {
        private readonly IRoleManualRepository _roleManualRepository;
        public RoleManualService(IRoleManualRepository roleManualRepository)
        {
            _roleManualRepository = roleManualRepository;
        }

        public async Task DeleteById(Guid id)
            => await _roleManualRepository.DeleteById(id);

        public async Task<RoleManual> Get(Guid id)
            => await _roleManualRepository.Get(id);

        public async Task<List<RoleManual>> GetAllBySolution(int solution)
            => await _roleManualRepository.GetAllBySolution(solution);

        public async Task<object> GetDataDatatable(DataTablesStructs.SentParameters sentParameters, int solution, string search = null)
            => await _roleManualRepository.GetDataDatatable(sentParameters, solution, search);

        public async Task Insert(RoleManual manual)
            => await _roleManualRepository.Insert(manual);

        public async Task Update(RoleManual manual)
            => await _roleManualRepository.Update(manual);
    }
}
