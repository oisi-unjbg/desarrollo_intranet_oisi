using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Interfaces;
using DocumentFormat.OpenXml.Office2010.Excel;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Cafeteria.Implementations
{
    public class CafeteriaTermRepository : Repository<CafeteriaTerm>, ICafeteriaTermRepository
    {
        public CafeteriaTermRepository(AkdemicContext context) : base(context) { }

        public async Task<CafeteriaTerm> GetActiveCafeteriaTerm()
        {
            return await _context.CafeteriaTerms.Where(x => (x.DateBegin.Date <= DateTime.UtcNow.Date && x.DateEnd > DateTime.UtcNow.Date)).FirstOrDefaultAsync();
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetCafeteriaTermDatatable(DataTablesStructs.SentParameters sentParameters, string searchValue = null)
        {
            var query = _context.CafeteriaTerms.OrderByDescending(x => x.CreatedAt).AsQueryable();
            if (!string.IsNullOrEmpty(searchValue))
                query = query.Where(x => x.Term.Name.Trim().ToLower().Contains(searchValue.Trim().ToLower()));

            var recordsFiltered = 0;

            recordsFiltered = await query.CountAsync();
            var data = await query
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    x.Term.Name,
                    dateBegin = x.DateBegin.ToLocalDateFormat(),
                    dateEnd = x.DateEnd.ToLocalDateFormat(),
                    x.Status,
                    StatusText = ConstantHelpers.CAFETERIA_SERVICE_ENROLLMENT_TERM.VALUES.ContainsKey(x.Status) ?
                        ConstantHelpers.CAFETERIA_SERVICE_ENROLLMENT_TERM.VALUES[x.Status] : "",
                    Exist = x.CafeteriaWeeks.Any(y=>y.CafeteriaTermId == x.Id && y.CafeteriaDays
                        .Any(z=>z.CafeteriaWeekId == y.Id && z.CafeteriaAssistances
                        .Any(o=>o.CafeteriaDayId == z.Id)))
                    //Exist = x.CafeteriaPostulationEnrollmentTerms
                    //.Any(y=> y.CafeteriaTermId == x.Id && y.UserCafeteriaServiceEnrollmentTerms
                    //.Any(z=>z.CafeteriaPostulationEnrollmentTermId == y.Id && z.UserCafeteriaEnrollmentTermDailyAssistances
                    //.Any(o=>o.UserCafeteriaServiceEnrollmentTermId == z.Id))),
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

        public async Task<DataTablesStructs.ReturnedData<object>> GetCafeteriaTermByStudentDatatable(DataTablesStructs.SentParameters sentParameters, Guid studentId, string searchValue = null)
        {
            var query = _context.CafeteriaTerms.OrderByDescending(x => x.CreatedAt).AsQueryable();
            if (!string.IsNullOrEmpty(searchValue))
                query = query.Where(x => x.Term.Name.Trim().ToLower().Contains(searchValue.Trim().ToLower()));

            var recordsFiltered = 0;

            recordsFiltered = await query.CountAsync();
            var data = await query
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    x.Term.Name,
                    dateBegin = x.DateBegin.ToLocalDateFormat(),
                    dateEnd = x.DateEnd.ToLocalDateFormat(),
                    //IsPostulated = x.CafeteriaPostulationEnrollmentTerms.Where(y => y.InstitutionalWelfareCafeteriaBenefit.StudentId == studentId).Any(),
                    //PostulationStatus = x.CafeteriaPostulationEnrollmentTerms.Where(y => y.InstitutionalWelfareCafeteriaBenefit.StudentId == studentId).Select(z => z.Status).FirstOrDefault(),
                    //PostulationStatusText = ConstantHelpers.CAFETERIA_POSTULATION.VALUES
                    //.ContainsKey(x.CafeteriaPostulationEnrollmentTerms.Where(y => y.InstitutionalWelfareCafeteriaBenefit.StudentId == studentId).Select(z => z.Status).FirstOrDefault()) ?
                    //    ConstantHelpers.CAFETERIA_POSTULATION.VALUES[x.CafeteriaPostulationEnrollmentTerms.Where(y => y.InstitutionalWelfareCafeteriaBenefit.StudentId == studentId).Select(z => z.Status).FirstOrDefault()] : "",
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

        public async Task<object> GetCustom(Guid id)
        {
            var result = await _context.CafeteriaTerms.Where(x => x.Id == id).Select(x => new
            {
                x.Id,
                DateBegin = x.DateBegin.ToLocalDateFormat(),
                DateEnd = x.DateEnd.ToLocalDateFormat(),
                x.DaysPerWeek,

                x.HasBreakfast,
                BreakfastBegin = x.BreakfastBegin.ToLocalDateTimeFormatUtc(),
                BreakfastEnd = x.BreakfastEnd.ToLocalDateTimeFormatUtc(),

                x.HasLunch,
                LunchBegin = x.LunchBegin.ToLocalDateTimeFormatUtc(),
                LunchEnd = x.LunchEnd.ToLocalDateTimeFormatUtc(),

                x.HasDinner,
                DinnerBegin = x.DinnerBegin.ToLocalDateTimeFormatUtc(),
                DinnerEnd = x.DinnerEnd.ToLocalDateTimeFormatUtc(),

                x.TermId,
                TermName = x.Term.Name
            }).FirstOrDefaultAsync();
            return result;
        }

        public async Task<Term> FirstOrDefaultActiveTerm()
        {
            var result = await _context.Terms.Where(x => x.Status == 1).FirstOrDefaultAsync();
            return result;
        }

        public async Task<bool> AnyByTerm(Guid termId)
        {
            return await _context.CafeteriaTerms.AnyAsync(x => x.TermId == termId);
        }

    }
}
