using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Intranet.Implementations
{
    public class DeferredExamStudentCorrectionService : IDeferredExamStudentCorrectionService
    {
        private readonly IDeferredExamStudentCorrectionRepository _deferredExamStudentCorrectionRepository;

        public DeferredExamStudentCorrectionService(
            IDeferredExamStudentCorrectionRepository deferredExamStudentCorrectionRepository
            )
        {
            _deferredExamStudentCorrectionRepository = deferredExamStudentCorrectionRepository;
        }

        public async Task Delete(DeferredExamStudentCorrection entity)
            => await _deferredExamStudentCorrectionRepository.Delete(entity);

        public async Task<DeferredExamStudentCorrection> Get(Guid id)
            => await _deferredExamStudentCorrectionRepository.Get(id);

        public async Task<IEnumerable<DeferredExamStudentCorrection>> GetAll(string teacherId, Guid termId)
            => await _deferredExamStudentCorrectionRepository.GetAll(teacherId, termId);

        public async Task<DataTablesStructs.ReturnedData<object>> GetDataTable(DataTablesStructs.SentParameters sentParameters, Guid? termId = null, string searchValue = null, ClaimsPrincipal user = null)
            => await _deferredExamStudentCorrectionRepository.GetDataTable(sentParameters, termId, searchValue, user);

        public async Task Insert(DeferredExamStudentCorrection entity)
            => await _deferredExamStudentCorrectionRepository.Insert(entity);

        public async Task Update(DeferredExamStudentCorrection entity)
            => await _deferredExamStudentCorrectionRepository.Update(entity);
    }
}
