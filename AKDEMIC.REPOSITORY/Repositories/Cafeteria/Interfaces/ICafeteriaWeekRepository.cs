using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.REPOSITORY.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Cafeteria.Interfaces
{
    public interface ICafeteriaWeekRepository : IRepository<CafeteriaWeek>
    {
        Task<CafeteriaWeek> GetActiveWeek();
        Task DeleteByServiceTermId(Guid cafeteriaTermId);
    }
}
