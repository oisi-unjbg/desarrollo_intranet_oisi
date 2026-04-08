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
    public interface ICafeteriaDayRepository : IRepository<CafeteriaDay>
    {
        Task<CafeteriaDay> FirstOrDefaultById(Guid id);

        Task DeleteByServiceTermId(Guid enrollmentServiceTermId);

        Task<CafeteriaDay> GetActiveDayAndTurn(Guid cafeteriaWeekId);
        Task<CafeteriaDay> GetDayByDateTime(DateTime dateTime);

        Task<DataTablesStructs.ReturnedData<object>> GetTurnDatatable(DataTablesStructs.SentParameters sentParameters, Guid cafeteriaTermId, string date);
        
    }
}
