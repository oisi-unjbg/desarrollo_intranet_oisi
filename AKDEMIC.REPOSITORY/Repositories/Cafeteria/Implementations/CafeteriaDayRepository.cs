using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Interfaces;
using DocumentFormat.OpenXml.Drawing;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Cafeteria.Implementations
{
    public class CafeteriaDayRepository : Repository<CafeteriaDay>, ICafeteriaDayRepository
    {
        public CafeteriaDayRepository(AkdemicContext context) : base(context) { }

        public async Task<CafeteriaDay> FirstOrDefaultById(Guid id)
        {
            return await _context.CafeteriaDays.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<CafeteriaDay> GetActiveDayAndTurn(Guid cafeteriaWeekId)
        {
            //return await _context.CafeteriaServiceEnrollmentWeeklySchedules.FirstOrDefaultAsync(x => x.IsActive);
            var day = DateTime.Now.DayOfWeek;
            var today = DateTime.UtcNow;

            var entity = await _context.CafeteriaDays.Where(x => x.CafeteriaWeekId == cafeteriaWeekId).ToListAsync();
            var result = entity.Where(x => ConstantHelpers.WEEKDAY.TO_ENUM(x.DayOfWeek) == today.ToDefaultTimeZone().DayOfWeek
            && x.StartTime.ToDefaultTimeZone() <= today.ToDefaultTimeZone()
            && x.EndTime.ToDefaultTimeZone() >= today.ToDefaultTimeZone()).FirstOrDefault();
            

            return result;
        }

        public async Task DeleteByServiceTermId(Guid cafeteriaTermId)
        {
            var list = await _context.CafeteriaDays.Where(x => x.CafeteriaWeek.CafeteriaTermId == cafeteriaTermId).ToListAsync();

            _context.CafeteriaDays.RemoveRange(list);

            await _context.SaveChangesAsync();
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetTurnDatatable(DataTablesStructs.SentParameters sentParameters, Guid cafeteriaTermId ,string date)
        {
            var query = _context.CafeteriaDays.Where(x=>x.CafeteriaWeek.CafeteriaTermId == cafeteriaTermId).OrderByDescending(x => x.StartTime.Date).AsQueryable();
            
            if (!string.IsNullOrEmpty(date))
                query = query.Where(x => x.StartTime.Date == ConvertHelpers.DatepickerToDatetime(date).Date);

            var recordsFiltered = 0;

            recordsFiltered = await query.CountAsync();
            var data = await query
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    TypeText = ConstantHelpers.CAFETERIA_TURN_TYPE.VALUES.ContainsKey(x.Type) ?
                    ConstantHelpers.CAFETERIA_TURN_TYPE.VALUES[x.Type] : "",
                    DateStr = x.StartTime.ToLocalDateFormat(),
                    TimeBegin = x.StartTime.ToLocalTimeFormat(),
                    TimeEnd = x.EndTime.ToLocalTimeFormat(),
                })
                .ToListAsync();

            var recordsTotal = data.Count;

            return new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };
        }

        public async Task<CafeteriaDay> GetDayByDateTime(DateTime dateTime)
        {
            return await _context.CafeteriaDays.FirstOrDefaultAsync(x => x.StartTime <= dateTime && x.EndTime >= dateTime);
        }


    }
}
