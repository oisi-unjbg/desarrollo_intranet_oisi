using AKDEMIC.ENTITIES.Base;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.REPOSITORY.Repositories.Scale.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Scale.Templates.Education;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Scale.Implementations
{
    public class WorkerLanguageStudyService : IWorkerLanguageStudyService
    {
        private readonly IWorkerLanguageStudyRepository _workerLanguageStudyRepository;

        public WorkerLanguageStudyService(IWorkerLanguageStudyRepository workerLanguageStudyRepository)
        {
            _workerLanguageStudyRepository = workerLanguageStudyRepository;
        }
        public Task Delete(WorkerLanguageStudy workerLanguageStudy)
            => _workerLanguageStudyRepository.Delete(workerLanguageStudy);

        public Task<WorkerLanguageStudy> Get(Guid workerLanguageStudyId)
            => _workerLanguageStudyRepository.Get(workerLanguageStudyId);

        public Task<IEnumerable<WorkerLanguageStudy>> GetAll()
            => _workerLanguageStudyRepository.GetAll();

        public Task<List<WorkerLanguageStudy>> GetAllByUserId(string userId)
            => _workerLanguageStudyRepository.GetAllByUserId(userId);

        public Task<WorkerLanguageStudy> GetWithIncludes(Guid id)
            => _workerLanguageStudyRepository.GetWithIncludes(id);

        public Task<List<LanguageStudiesTemplate>> GetWorkerLanguageStudiesByPaginationParameters(string userId, PaginationParameter paginationParameter)
            => _workerLanguageStudyRepository.GetWorkerLanguageStudiesByPaginationParameters(userId, paginationParameter);

        public Task<int> GetWorkerLanguageStudiesQuantity(string userId)
            => _workerLanguageStudyRepository.GetWorkerLanguageStudiesQuantity(userId);

        public Task Insert(WorkerLanguageStudy workerLanguageStudy)
            => _workerLanguageStudyRepository.Insert(workerLanguageStudy);

        public Task Update(WorkerLanguageStudy workerLanguageStudy)
            => _workerLanguageStudyRepository.Update(workerLanguageStudy);
    }
}
