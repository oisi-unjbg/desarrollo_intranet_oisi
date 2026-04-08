using AKDEMIC.ENTITIES.Base;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.REPOSITORY.Repositories.Scale.Templates.Education;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.SERVICE.Services.Scale.Interfaces
{
    public interface IWorkerLanguageStudyService
    {
        Task<WorkerLanguageStudy> Get(Guid workerLanguageStudyId);
        Task<WorkerLanguageStudy> GetWithIncludes(Guid id);
        Task<IEnumerable<WorkerLanguageStudy>> GetAll();
        Task<List<WorkerLanguageStudy>> GetAllByUserId(string userId);
        Task Insert(WorkerLanguageStudy workerLanguageStudy);
        Task Update(WorkerLanguageStudy workerLanguageStudy);
        Task Delete(WorkerLanguageStudy workerLanguageStudy);
        Task<int> GetWorkerLanguageStudiesQuantity(string userId);
        Task<List<LanguageStudiesTemplate>> GetWorkerLanguageStudiesByPaginationParameters(string userId, PaginationParameter paginationParameter);
    }
}
