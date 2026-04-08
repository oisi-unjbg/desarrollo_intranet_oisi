using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Enrollment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Enrollment.Interfaces
{
    public interface ISpecialEnrollmentFeeDetailService
    {
        Task<object> GetDataDatatable(DataTablesStructs.SentParameters sentParameters, Guid termId);
        Task<List<SpecialEnrollmentFeeDetail>> GetAllByTerm(Guid termId);
        Task<SpecialEnrollmentFeeDetail> Get(Guid id);
        Task Insert(SpecialEnrollmentFeeDetail detail);
        Task Update(SpecialEnrollmentFeeDetail detail);
        Task DeleteById(Guid id);

    }
}
