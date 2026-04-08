using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Cafeteria.Interfaces
{
    public interface ICafeteriaWeekService
    {
        
        Task<CafeteriaWeek> Get(Guid id);
        Task<CafeteriaWeek> Add(CafeteriaWeek cafeteriaServiceEnrollmentTermSchedule);
        Task Insert(CafeteriaWeek week);
        Task Update(CafeteriaWeek week);
        Task<CafeteriaWeek> GetActiveWeek();
        Task DeleteByServiceTermId(Guid enrollmentServiceTermId);

    }
}
