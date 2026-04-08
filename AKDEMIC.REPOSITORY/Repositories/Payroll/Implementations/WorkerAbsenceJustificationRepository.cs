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
    public class WorkerAbsenceJustificationRepository : Repository<WorkerAbsenceJustification>, IWorkerAbsenceJustificationRepository
    {
        public WorkerAbsenceJustificationRepository(AkdemicContext context) : base(context) { }
        public async Task<DataTablesStructs.ReturnedData<object>> GetAllWorkerAbsenceJustificationsDatatable(DataTablesStructs.SentParameters sentParameters, int state ,string searchValue = null)
        {
            Expression<Func<WorkerAbsenceJustification, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.User.UserName);
                    break;
                case "1":
                    orderByPredicate = (x) => x.User.FullName;
                    break;
                case "2":
                    orderByPredicate = ((x) => x.Reason);
                    break;
                case "3":
                    orderByPredicate = (x) => x.RegisterDate;
                    break;
                case "4":
                    orderByPredicate = ((x) => x.State);
                    break;
            }

            var query = _context.WorkerAbsenceJustifications.AsNoTracking();

            if(state != -1)
            {
                query = query.Where(x => x.State == state);
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.Reason.ToUpper().Contains(searchValue.ToUpper()));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    UserName = x.User.UserName,
                    FullName = x.User.FullName,
                    x.Reason,
                    RegisterDateStr = x.RegisterDate.ToLocalDateFormat(),
                    x.State,
                    StateText = ConstantHelpers.WORKERABSENCEJUSTIFICATION.STATE.VALUES.ContainsKey(x.State) ?
                        ConstantHelpers.WORKERABSENCEJUSTIFICATION.STATE.VALUES[x.State] : "",
                        x.RequestDocumentPath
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

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllWorkerAbsenceJustificationsByUserIdDatatable(DataTablesStructs.SentParameters sentParameters, string userId , int state, string searchValue = null)
        {
            Expression<Func<WorkerAbsenceJustification, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.Reason);
                    break;
                case "1":
                    orderByPredicate = (x) => x.RegisterDate;
                    break;
                case "2":
                    orderByPredicate = ((x) => x.State);
                    break;
            }

            var query = _context.WorkerAbsenceJustifications.Where( x=> x.UserId == userId).AsNoTracking();

            if (state != -1)
            {
                query = query.Where(x => x.State == state);
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.Reason.ToUpper().Contains(searchValue.ToUpper()));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    x.Reason,
                    RegisterDateStr = x.RegisterDate.ToLocalDateFormat(),
                    x.State,
                    StateText = ConstantHelpers.WORKERABSENCEJUSTIFICATION.STATE.VALUES.ContainsKey(x.State) ?
                        ConstantHelpers.WORKERABSENCEJUSTIFICATION.STATE.VALUES[x.State] : "",
                    x.RequestDocumentPath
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
