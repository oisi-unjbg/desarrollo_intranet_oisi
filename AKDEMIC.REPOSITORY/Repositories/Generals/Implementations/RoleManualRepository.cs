using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Enrollment.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Generals.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Generals.Implementations
{
    public class RoleManualRepository : Repository<RoleManual>, IRoleManualRepository
    {
        public RoleManualRepository(AkdemicContext context) : base(context)
        {
        }

        public async Task<List<RoleManual>> GetAllBySolution(int solution)
        {
            var manuals = await _context.RoleManuals
                .Where(x => x.Solution == solution)
                .ToListAsync();

            return manuals;
        }

        public async Task<object> GetDataDatatable(DataTablesStructs.SentParameters sentParameters, int solution, string search = null)
        {
            Expression<Func<RoleManual, dynamic>> orderByPredicate = null;

            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = (x) => x.Role.Name;
                    break;
                default:
                    orderByPredicate = (x) => x.Role.Name;
                    break;
            }

            var query = _context.RoleManuals
                .Where(x => x.Solution == solution)
                .AsNoTracking();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.Role.Name.ToUpper().Contains(search.ToUpper()));

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .Select(x => new
                {
                    id = x.Id,
                    roleId = x.RoleId,
                    role = x.Role.Name,
                    fileUrl = x.FileUrl,
                })
                .ToListAsync();

            return new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsFiltered
            };
        }
    }
}
