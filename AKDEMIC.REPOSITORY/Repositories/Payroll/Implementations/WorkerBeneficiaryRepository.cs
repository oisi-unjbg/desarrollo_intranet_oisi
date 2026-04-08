using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Payroll;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Payroll.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Payroll.Implementations
{
    public class WorkerBeneficiaryRepository : Repository<WorkerBeneficiary>, IWorkerBeneficiaryRepository
    {
        public WorkerBeneficiaryRepository(AkdemicContext context) : base(context) { }

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllByWorkerDatatable(DataTablesStructs.SentParameters sentParameters, Guid workerId, string searchValue = null)
        {
            Expression<Func<WorkerBeneficiary, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.Name);
                    break;
                case "1":
                    orderByPredicate = (x) => x.StartWorkingTerm.StartDate;
                    break;
                case "2":
                    orderByPredicate = ((x) => x.EndWorkingTerm.StartDate);
                    break;
            }

            var query = _context.WorkerBeneficiaries.AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.Name.ToUpper().Contains(searchValue.ToUpper()));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    StartWorkingTerm = $"{x.StartWorkingTerm.Year}-{x.StartWorkingTerm.MonthNumber}{x.StartWorkingTerm.Number}",
                    EndWorkingTerm = $"{x.EndWorkingTerm.Year}-{x.EndWorkingTerm.MonthNumber}{x.EndWorkingTerm.Number}",
                })
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .ToListAsync();

            int recordsTotal = data.Count;

            return new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };
        }
    }
}
