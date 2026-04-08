using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces
{
    public interface IRoleManualRepository : IRepository<RoleManual>
    {
        Task<object> GetDataDatatable(DataTablesStructs.SentParameters sentParameters, int solution, string search = null);
        Task<List<RoleManual>> GetAllBySolution(int solution);
    }
}
