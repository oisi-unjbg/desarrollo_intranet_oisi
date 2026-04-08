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
    public class WorkerProfessionalSchoolRepository : Repository<WorkerProfessionalSchool>, IWorkerProfessionalSchoolRepository
    {
        public WorkerProfessionalSchoolRepository(AkdemicContext context) : base(context) { }

        public async Task<List<WorkerProfessionalSchool>> GetAllByUserId(string userId)
        {
            return await _context.WorkerProfessionalSchools.Where(x => x.UserId == userId).AsQueryable().ToListAsync();
        }

        public async Task<int> GetWorkerProfessionalSchoolsQuantity(string userId)
        {
            var records = await _context.WorkerProfessionalSchools
                .Where(x => x.UserId == userId)
                .CountAsync();

            return records;
        }

        public async Task<List<ProfesionalSchoolTemplate>> GetWorkerProfessionalSchoolsByPaginationParameters(string userId, PaginationParameter paginationParameter)
        {
            var query = _context.WorkerProfessionalSchools
                .Where(x => x.UserId == userId)
                .AsQueryable();

            switch (paginationParameter.SortField)
            {
                case "0":
                    query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.Specialty) : query.OrderBy(q => q.Specialty);
                    break;
                case "1":
                    query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.Institution.Name) : query.OrderBy(q => q.Institution.Name);
                    break;
                case "2":
                    query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.ExpeditionDate) : query.OrderBy(q => q.ExpeditionDate);
                    break;
                case "3":
                    query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.EndDate) : query.OrderBy(q => q.EndDate);
                    break;
                case "4":
                    query = paginationParameter.SortOrder.Equals(paginationParameter.BaseOrder) ? query.OrderByDescending(q => q.WorkerStudyModality) : query.OrderBy(q => q.WorkerStudyModality);
                    break;
            }

            var pagedList = await query.Skip(paginationParameter.CurrentNumber).Take(paginationParameter.RecordsPerPage)
                .Select(x => new ProfesionalSchoolTemplate
                {
                    Id = x.Id,
                    Specialty = x.Specialty,
                    Institution = x.Institution.Name ?? "-",
                    ExpeditionFormattedDate = x.ExpeditionDate.ToLocalDateFormat(),
                    StudyDocument = x.StudyDocument,
                    WorkerStudyModality = x.WorkerStudyModality != null && CORE.Helpers.ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES.ContainsKey(x.WorkerStudyModality.Value) ?
                        CORE.Helpers.ConstantHelpers.SCALE_WORKER_STUDY_MODALITY.VALUES[x.WorkerStudyModality.Value] : "",
                    Vigency = x.EndDate > DateTime.UtcNow ? x.EndDate.ToLocalDateFormat() : "No Vigente"
                }).ToListAsync();

            return pagedList;
        }

        public async Task<WorkerProfessionalSchool> GetWithIncludes(Guid id)
        {
            var query = await _context.WorkerProfessionalSchools.Include(x => x.Institution).Where(x => x.Id == id).FirstOrDefaultAsync();

            return query;
        }
    }
}
