using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Intranet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Intranet.Interfaces
{
    public interface IDeferredExamStudentCorrectionService
    {
        Task Insert(DeferredExamStudentCorrection entity);
        Task Update(DeferredExamStudentCorrection entity);
        Task Delete(DeferredExamStudentCorrection entity);
        Task<DeferredExamStudentCorrection> Get(Guid id);
        Task<IEnumerable<DeferredExamStudentCorrection>> GetAll(string teacherId, Guid termId);
        Task<DataTablesStructs.ReturnedData<object>> GetDataTable(DataTablesStructs.SentParameters sentParameters, Guid? termId = null, string searchValue = null, ClaimsPrincipal user = null);
    }
}
