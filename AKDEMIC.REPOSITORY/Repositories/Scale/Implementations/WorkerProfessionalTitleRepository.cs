using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Base;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Scale.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Scale.Templates.Education;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.REPOSITORY.Repositories.Scale.Implementations
{
    public class WorkerProfessionalTitleRepository : Repository<WorkerProfessionalTitle>, IWorkerProfessionalTitleRepository
    {
        public WorkerProfessionalTitleRepository(AkdemicContext context) : base(context) { }

        public async Task<List<WorkerProfessionalTitle>> GetAllByUserId(string userId)
        {
            return await _context.WorkerProfessionalTitles.Include(x => x.Institution).Where(x => x.UserId == userId).AsQueryable().ToListAsync();
        }

        public async Task<int> GetWorkerProfessionalTitlesQuantity(string userId)
        {
            var records = await _context.WorkerProfessionalTitles
                .Where(x => x.UserId == userId)
                .CountAsync();

            return records;
        }

        public async Task<List<ProfessionalTitlesTemplate>> GetWorkerProfessionalTitlesByPaginationParameters(string userId, PaginationParameter paginationParameter)
        {
            var query = _context.WorkerProfessionalTitles
                .Where(x => x.UserId == userId)
                .AsQueryable();

            switch (paginationParameter.SortField)
            {
                case "0":
                    query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.Name) : query.OrderBy(q => q.Name);
                    break;
                case "1":
                    query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.Specialty) : query.OrderBy(q => q.Specialty);
                    break;
                case "2":
                    query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.Institution.Name) : query.OrderBy(q => q.Institution.Name);
                    break;
                case "3":
                    query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.ExpeditionDate) : query.OrderBy(q => q.ExpeditionDate);
                    break;
                case "4":
                    query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.WorkerStudyModality) : query.OrderBy(q => q.WorkerStudyModality);
                    break;
            }

            var pagedList = await query.Skip(paginationParameter.CurrentNumber).Take(paginationParameter.RecordsPerPage)
                .Select(x => new ProfessionalTitlesTemplate
                {
                    Id = x.Id,
                    Name = x.Name,
                    Specialty = x.Specialty,
                    Institution = x.Institution.Name,
                    ExpeditionFormattedDate = x.ExpeditionDate.ToLocalDateFormat(),
                    WorkerStudyModality = x.WorkerStudyModality != null && CORE.Helpers.ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES.ContainsKey(x.WorkerStudyModality.Value) ?
                        CORE.Helpers.ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES[x.WorkerStudyModality.Value] : "",
                    StudyDocument = x.StudyDocument
                }).ToListAsync();

            return pagedList;
        }

        public async Task<WorkerProfessionalTitle> GetWithIncludes(Guid id)
        {
            var query = await _context.WorkerProfessionalTitles.Include(x => x.Institution).Where(x => x.Id == id).FirstOrDefaultAsync();

            return query;
        }
    }
}
