using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Payroll;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Cafeteria.Interfaces
{
    public interface ICafeteriaTermService
    {
        Task<DataTablesStructs.ReturnedData<object>> GetCafeteriaTermDatatable(DataTablesStructs.SentParameters sentParameters, string searchValue = null);
        Task<DataTablesStructs.ReturnedData<object>> GetCafeteriaTermByStudentDatatable(DataTablesStructs.SentParameters sentParameters, Guid studentId, string searchValue = null);
        Task Insert(CafeteriaTerm cafeteriaServiceEnrollmentTerm);
        Task Update(CafeteriaTerm cafeteriaServiceEnrollmentTerm);
        Task Delete(Guid id);
        Task<CafeteriaTerm> GetActiveCafeteriaTerm();
        Task<object> GetCustom(Guid id);
        Task<bool> AnyByTerm(Guid termId);

        Task<CafeteriaTerm> Get(Guid id);

    }
}
