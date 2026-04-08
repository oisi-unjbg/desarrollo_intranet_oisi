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
    public class WorkerPermitRequestRepository : Repository<WorkerPermitRequest>, IWorkerPermitRequestRepository
    {
        public WorkerPermitRequestRepository(AkdemicContext context) : base(context) { }

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllPermitByUserRequestDatatable(DataTablesStructs.SentParameters sentParameters, string userId, int? type = null, int? state = null, string searchValue = null)
        {
            Expression<Func<WorkerPermitRequest, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = (x) => x.Type;
                    break;
                case "1":
                    orderByPredicate = (x) => x.IsRemunerated;
                    break;
                case "2":
                    orderByPredicate = (x) => x.Reason;
                    break;
                case "3":
                    orderByPredicate = (x) => x.State;
                    break;
                case "4":
                    orderByPredicate = (x) => x.BeginDate;
                    break;
                case "5":
                    orderByPredicate = (x) => x.EndDate;
                    break;
            }

            var query = _context.WorkerPermitRequests
                .Where(x => x.Worker.UserId == userId)
                .AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.Reason.ToUpper().Contains(searchValue.ToUpper()));
            }

            if (type != null)
                query = query.Where(x => x.Type == type);

            if (state != null)
                query = query.Where(x => x.State == state);

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    x.Reason,
                    x.Type,
                    TypeText = ConstantHelpers.WORKERPERMITREQUEST.TYPE.VALUES.ContainsKey(x.Type) ?
                        ConstantHelpers.WORKERPERMITREQUEST.TYPE.VALUES[x.Type] : "",
                    x.State,
                    StateText = ConstantHelpers.WORKERPERMITREQUEST.STATE.VALUES.ContainsKey(x.State) ?
                        ConstantHelpers.WORKERPERMITREQUEST.STATE.VALUES[x.State] : "",
                    BeginDate = x.BeginDate.ToLocalDateFormat(),
                    EndDate = x.EndDate.ToLocalDateFormat(),
                    x.IsRemunerated,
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

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllPermitRequestDatatable(DataTablesStructs.SentParameters sentParameters, int? type = null, int? state = null, string searchValue = null)
        {
            Expression<Func<WorkerPermitRequest, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = (x) => x.Worker.User.UserName;
                    break;
                case "1":
                    orderByPredicate = (x) => x.Worker.User.FullName;
                    break;
                case "2":
                    orderByPredicate = (x) => x.Type;
                    break;
                case "3":
                    orderByPredicate = (x) => x.IsRemunerated;
                    break;
                case "4":
                    orderByPredicate = (x) => x.State;
                    break;
                case "5":
                    orderByPredicate = (x) => x.BeginDate;
                    break;
                case "6":
                    orderByPredicate = (x) => x.EndDate;
                    break;
            }

            var query = _context.WorkerPermitRequests.AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.Worker.User.UserName.ToUpper().Contains(searchValue.ToUpper()) ||
                                        x.Worker.User.FullName.ToUpper().Contains(searchValue.ToUpper()));
            }

            if (type != null)
                query = query.Where(x => x.Type == type);

            if (state != null)
                query = query.Where(x => x.State == state);

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    x.Worker.User.UserName,
                    x.Worker.User.FullName,
                    x.Type,
                    TypeText = ConstantHelpers.WORKERPERMITREQUEST.TYPE.VALUES.ContainsKey(x.Type) ?
                        ConstantHelpers.WORKERPERMITREQUEST.TYPE.VALUES[x.Type] : "",
                    x.State,
                    StateText = ConstantHelpers.WORKERPERMITREQUEST.STATE.VALUES.ContainsKey(x.State) ?
                        ConstantHelpers.WORKERPERMITREQUEST.STATE.VALUES[x.State] : "",
                    BeginDate = x.BeginDate.ToLocalDateFormat(),
                    EndDate = x.EndDate.ToLocalDateFormat(),
                    x.IsRemunerated,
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
