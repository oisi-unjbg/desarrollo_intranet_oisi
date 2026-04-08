using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Generals.Interfaces
{
    public interface IRoleManualService
    {
        Task<object> GetDataDatatable(DataTablesStructs.SentParameters sentParameters, int solution, string search = null);
        Task<List<RoleManual>> GetAllBySolution(int solution);
        Task<RoleManual> Get(Guid id);
        Task Insert(RoleManual manual);
        Task Update(RoleManual manual);
        Task DeleteById(Guid id);
    }
}
