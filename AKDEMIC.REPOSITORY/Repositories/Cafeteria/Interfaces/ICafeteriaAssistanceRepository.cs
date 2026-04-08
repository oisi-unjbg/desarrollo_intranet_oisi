using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Templates.CafeteriaAssistance;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Cafeteria.Interfaces
{
    public interface ICafeteriaAssistanceRepository : IRepository<CafeteriaAssistance>
    {
       Task<bool> AnyByEnrollmentServiceTermId(Guid cafeteriaTermId);
       Task<object> GetCafeteriaStudentsWithServiceForAssistanceDatatableClientSide(Guid termId, Guid cafeteriaDayId);
       Task<List<HistoricCafeteriaAssistanceTemplate>> GetHistoricAssistance(Guid termId, string date, byte? type);
       Task<List<CafeteriaAssistanceDetailTemplate>> GetAssistanceDetail(Guid studentId, string date);
       Task<bool> AnyByStudentAndDay(Guid studentId, Guid dayId);
       Task<CafeteriaAssistance> FindByStudentAndDay(Guid studentId, Guid dayId);

    }
}
