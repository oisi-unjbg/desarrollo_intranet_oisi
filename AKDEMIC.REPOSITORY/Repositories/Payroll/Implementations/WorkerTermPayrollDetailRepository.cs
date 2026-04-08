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
    public class WorkerTermPayrollDetailRepository : Repository<WorkerTermPayrollDetail>, IWorkerTermPayrollDetailRepository
    {
        public WorkerTermPayrollDetailRepository(AkdemicContext context) : base(context)
        {
        }

        public async Task<bool> AnyByTerm(Guid workingTermId)
        {
            return await _context.WorkerTermPayrollDetails.AnyAsync(x => x.WorkingTermId == workingTermId);
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllWorkersByWorkingTerm(DataTablesStructs.SentParameters sentParameters, Guid? workingTermId, string searchValue = null)
        {
            Expression<Func<WorkerTermPayrollDetail, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.Worker.User.WorkerLaborInformation.WorkerCode);
                    break;
                case "1":
                    orderByPredicate = (x) => x.Worker.User.RawFullName;
                    break;
                case "2":
                    orderByPredicate = ((x) => x.Worker.User.Dni);
                    break;
                case "3":
                    orderByPredicate = ((x) => x.Worker.User.WorkerLaborInformation.EntryDate);
                    break;
                case "4":
                    orderByPredicate = ((x) => x.Worker.User.WorkerLaborInformation.LaborType);
                    break;
            }

            var query = _context.WorkerTermPayrollDetails.AsNoTracking();

            if (workingTermId != null)
            {
                query = query.Where(x => x.WorkingTermId == workingTermId);
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.Worker.User.WorkerLaborInformation.WorkerCode.Trim().ToUpper().Contains(searchValue.Trim().ToUpper()) ||
                                    x.Worker.User.Name.Trim().ToUpper().Contains(searchValue.Trim().ToUpper()) ||
                                    x.Worker.User.MaternalSurname.Trim().ToUpper().Contains(searchValue.Trim().ToUpper()) ||
                                    x.Worker.User.PaternalSurname.Trim().ToUpper().Contains(searchValue.Trim().ToUpper()) ||
                                    x.Worker.User.Dni.Trim().ToUpper().Contains(searchValue.Trim().ToUpper()));

            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    x.WorkerId,
                    x.WorkingTermId,
                    x.Worker.User.WorkerLaborInformation.WorkerCode,
                    x.Worker.User.FullName,
                    x.Worker.User.Dni,
                    EntryDate = x.Worker.User.WorkerLaborInformation.EntryDate.HasValue ? x.Worker.User.WorkerLaborInformation.EntryDate.ToLocalDateFormat() : "",
                    LaborType = x.Worker.User.WorkerLaborInformation.LaborType.HasValue ? ConstantHelpers.USER_LABOR_INFORMATION.LABOR_TYPES.VALUES[x.Worker.User.WorkerLaborInformation.LaborType.Value] : "-",
                    LaborCondition = x.Worker.User.WorkerLaborInformation.WorkerLaborCondition != null ? x.Worker.User.WorkerLaborInformation.WorkerLaborCondition.Name : "-",
                    WorkingTerm = $"{x.WorkingTerm.Year}{x.WorkingTerm.MonthNumber}{x.WorkingTerm.Number}"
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
