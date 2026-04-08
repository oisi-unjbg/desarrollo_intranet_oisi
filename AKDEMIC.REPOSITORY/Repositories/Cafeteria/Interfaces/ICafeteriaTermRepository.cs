using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.REPOSITORY.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Cafeteria.Interfaces
{
    public interface ICafeteriaTermRepository : IRepository<CafeteriaTerm>
    {
        Task<DataTablesStructs.ReturnedData<object>> GetCafeteriaTermDatatable(DataTablesStructs.SentParameters sentParameters, string searchValue = null);
        Task<DataTablesStructs.ReturnedData<object>> GetCafeteriaTermByStudentDatatable(DataTablesStructs.SentParameters sentParameters, Guid studentId, string searchValue = null);
        Task<object> GetCustom(Guid id);
        Task<CafeteriaTerm> GetActiveCafeteriaTerm();
        Task<bool> AnyByTerm(Guid termId);
    }
}
