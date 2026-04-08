using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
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
    public class WorkingDayAbsenceJustificationRepository : Repository<WorkingDayAbsenceJustification>, IWorkingDayAbsenceJustificationRepository
    {
        public WorkingDayAbsenceJustificationRepository(AkdemicContext context) : base(context) { }

        public async Task<IEnumerable<WorkingDayAbsenceJustification>> GetByJustificationAll(Guid workerAbsenceJustificationId)
        {
            return await _context.WorkingDayAbsenceJustifications.Where(x => x.WorkerAbsenceJustificationId == workerAbsenceJustificationId)
                .ToListAsync();
        }
        public async Task<DataTablesStructs.ReturnedData<object>> GetAllWorkingDayAbsenceJustificationsDatatable(DataTablesStructs.SentParameters sentParameters, Guid workerAbsenceJustificationId)
        {
            Expression<Func<WorkingDayAbsenceJustification, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.WorkingDay.RegisterDate);
                    break;
            }

            var query = _context.WorkingDayAbsenceJustifications.Where(x=>x.WorkerAbsenceJustificationId == workerAbsenceJustificationId).AsNoTracking();

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    RegisterDateStr = x.WorkingDay.RegisterDate.ToLocalDateFormat(),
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

        public async Task DeleteAllByWorkerAbsenceJustificationId(Guid workerAbsenceJustificationId)
        {
            var list = await _context.WorkingDayAbsenceJustifications.Where(x => x.WorkerAbsenceJustificationId == workerAbsenceJustificationId).ToListAsync();

            _context.WorkingDayAbsenceJustifications.RemoveRange(list);

            await _context.SaveChangesAsync();
        }

        public async Task<List<WorkingDayAbsenceJustification>> GetById(Guid workerAbsenceJustificationId)
        {
            var list = await _context.WorkingDayAbsenceJustifications.Where(x => x.WorkerAbsenceJustificationId == workerAbsenceJustificationId).ToListAsync();

            return list;
        }

    }
}
