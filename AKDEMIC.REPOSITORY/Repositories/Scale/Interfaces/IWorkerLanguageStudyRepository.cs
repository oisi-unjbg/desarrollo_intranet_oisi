using AKDEMIC.ENTITIES.Base;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Repositories.Scale.Templates.Education;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Scale.Interfaces
{
    public interface IWorkerLanguageStudyRepository : IRepository<WorkerLanguageStudy>
    {
        Task<WorkerLanguageStudy> GetWithIncludes(Guid id);
        Task<List<WorkerLanguageStudy>> GetAllByUserId(string userId);
        Task<int> GetWorkerLanguageStudiesQuantity(string userId);
        Task<List<LanguageStudiesTemplate>> GetWorkerLanguageStudiesByPaginationParameters(string userId, PaginationParameter paginationParameter);
    }
}
