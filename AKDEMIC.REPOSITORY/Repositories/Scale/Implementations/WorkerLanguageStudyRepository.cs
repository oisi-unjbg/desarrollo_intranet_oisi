using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Base;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Scale.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Scale.Templates.Education;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Scale.Implementations
{
    public class WorkerLanguageStudyRepository: Repository<WorkerLanguageStudy> , IWorkerLanguageStudyRepository
    {
        public WorkerLanguageStudyRepository(AkdemicContext context):base(context) { }

        public async Task<List<WorkerLanguageStudy>> GetAllByUserId(string userId)
        {
            var data = await _context.WorkerLanguageStudies
                .Include(x => x.Language)
                .Where(x => x.UserId == userId)
                .ToListAsync();

            return data;
        }

        public async Task<WorkerLanguageStudy> GetWithIncludes(Guid id)
        {
            var data = await _context.WorkerLanguageStudies
                .Include(x => x.Language)
                .Where(x => x.Id == id)
                .FirstOrDefaultAsync();

            return data;
        }

        public async Task<List<LanguageStudiesTemplate>> GetWorkerLanguageStudiesByPaginationParameters(string userId, PaginationParameter paginationParameter)
        {
            var query = _context.WorkerLanguageStudies
                            .Where(x => x.UserId == userId)
                            .AsQueryable();

            switch (paginationParameter.SortField)
            {
                case "0":
                    query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.InstitutionName) : query.OrderBy(q => q.InstitutionName);
                    break;
                case "1":
                    query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.Language.Name) : query.OrderBy(q => q.Language.Name);
                    break;
                case "2":
                    query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.Level) : query.OrderBy(q => q.Level);
                    break;
                case "3":
                    query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.WorkerStudyModality) : query.OrderBy(q => q.WorkerStudyModality);
                    break;
            }

            var pagedList = await query.Skip(paginationParameter.CurrentNumber).Take(paginationParameter.RecordsPerPage)
                .Select(x => new LanguageStudiesTemplate
                {
                    Id = x.Id,
                    InstitutionName = x.InstitutionName,
                    LanguageName = x.Language.Name,
                    Level = x.Level != null && CORE.Helpers.ConstantHelpers.WORKERLANGUAGESTUDY.LEVEL.VALUES.ContainsKey(x.Level.Value) ?
                        CORE.Helpers.ConstantHelpers.WORKERLANGUAGESTUDY.LEVEL.VALUES[x.Level.Value] : "",
                    WorkerStudyModality = x.WorkerStudyModality != null && CORE.Helpers.ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES.ContainsKey(x.WorkerStudyModality.Value) ?
                        CORE.Helpers.ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES[x.WorkerStudyModality.Value] : "",
                    StudyDocument = x.StudyDocument
                }).ToListAsync();

            return pagedList;
        }

        public async Task<int> GetWorkerLanguageStudiesQuantity(string userId)
        {
            var records = await _context.WorkerLanguageStudies.CountAsync(x => x.UserId == userId);

            return records;
        }
    }
}
