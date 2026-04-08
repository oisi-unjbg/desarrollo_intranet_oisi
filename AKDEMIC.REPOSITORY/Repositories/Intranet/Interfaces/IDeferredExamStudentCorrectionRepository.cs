using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces
{
    public interface IDeferredExamStudentCorrectionRepository : IRepository<DeferredExamStudentCorrection>
    {
        Task<IEnumerable<DeferredExamStudentCorrection>> GetAll(string teacherId, Guid termId);
        Task<DataTablesStructs.ReturnedData<object>> GetDataTable(DataTablesStructs.SentParameters sentParameters, Guid? termId = null, string searchValue = null, ClaimsPrincipal user = null);
    }
}
