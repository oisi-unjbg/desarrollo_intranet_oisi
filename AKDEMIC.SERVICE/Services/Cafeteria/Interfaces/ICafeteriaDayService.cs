using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Cafeteria.Interfaces
{
    public interface ICafeteriaDayService
    {
        Task Insert(CafeteriaDay cafeteriaServiceEnrollmentWeeklySchedule);
        Task Update(CafeteriaDay cafeteriaServiceEnrollmentWeeklySchedule);
        Task Delete(Guid id);

        Task<CafeteriaDay> FirstOrDefaultById(Guid id);
        Task<CafeteriaDay> GetActiveDayAndTurn(Guid cafeteriaWeekId);
        Task DeleteByServiceTermId(Guid enrollmentServiceTermId);

        Task<DataTablesStructs.ReturnedData<object>> GetTurnDatatable(DataTablesStructs.SentParameters sentParameters, Guid cafeteriaTermId, string date);

        Task<CafeteriaDay> GetDayByDateTime(DateTime dateTime);

    }
}
