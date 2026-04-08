using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.REPOSITORY.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces
{
    public interface ISpecialEnrollmentFeeDetailRepository : IRepository<SpecialEnrollmentFeeDetail>
    {
        Task<object> GetDataDatatable(DataTablesStructs.SentParameters sentParameters, Guid termId);
        Task<List<SpecialEnrollmentFeeDetail>> GetAllByTerm(Guid termId);

    }
}
