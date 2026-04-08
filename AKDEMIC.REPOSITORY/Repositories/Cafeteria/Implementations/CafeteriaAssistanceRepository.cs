using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Templates.CafeteriaAssistance;
using Amazon.S3.Model;
using Microsoft.EntityFrameworkCore;
using OpenXmlPowerTools;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Cafeteria.Implementations
{
    public class CafeteriaAssistanceRepository : Repository<CafeteriaAssistance>, ICafeteriaAssistanceRepository
    {
        public CafeteriaAssistanceRepository(AkdemicContext context) : base(context) { }

        public async Task<bool> AnyByEnrollmentServiceTermId(Guid cafeteriaTermId)
        {
           var exist = await _context.CafeteriaAssistances.AnyAsync(x=>x.CafeteriaDay.CafeteriaWeek.CafeteriaTermId == cafeteriaTermId);

           return exist;
        }

        public async Task<bool> AnyByStudentAndDay(Guid studentId, Guid dayId)
        {
            var exist = await _context.CafeteriaAssistances.AnyAsync(x => x.CafeteriaStudentManagmentId == studentId && x.CafeteriaDayId == dayId);

            return exist;
        }

        public async Task<CafeteriaAssistance> FindByStudentAndDay(Guid studentId, Guid dayId)
        {
            var result = await _context.CafeteriaAssistances.Where(x => x.CafeteriaStudentManagmentId == studentId && x.CafeteriaDayId == dayId).FirstOrDefaultAsync();

            return result;
        }

        public async Task<object> GetCafeteriaStudentsWithServiceForAssistanceDatatableClientSide(Guid termId, Guid cafeteriaDayId)
        {
            //lista de usuarios
            var query = _context.CafeteriaStudentManagments.Where(x => x.InstitutionalRecordCategorizationByStudent.TermId == termId && x.Status == ConstantHelpers.CAFETERIA_STUDENT_MANAGMENT.Approved && !x.InstitutionalRecordCategorizationByStudent.Student.Observations.Any(y => y.StudentId == x.InstitutionalRecordCategorizationByStudent.StudentId && y.Type == ConstantHelpers.OBSERVATION_TYPES.WITHDRAWN))
                .AsNoTracking();

            var data = await query
                .Select(x => new
                {
                    x.Id,
                    x.InstitutionalRecordCategorizationByStudent.Student.User.UserName,
                    x.InstitutionalRecordCategorizationByStudent.Student.User.FullName,
                    x.InstitutionalRecordCategorizationByStudent.Student.User.Email,
                    x.InstitutionalRecordCategorizationByStudent.Student.User.Document,
                    Career = x.InstitutionalRecordCategorizationByStudent.Student.Career.Name,
                    HasAssistance = x.CafeteriaAssistances.Any(y => y.CafeteriaStudentManagmentId == x.Id && y.CafeteriaDayId == cafeteriaDayId),
                    IsAbsent = x.CafeteriaAssistances.Where(y => y.CafeteriaStudentManagmentId == x.Id && y.CafeteriaDayId == cafeteriaDayId).Select(y => y.IsAbsent).FirstOrDefault()
                    //hasAssistance = _context.UserCafeteriaEnrollmentTermDailyAssistances.Any(y => y.UserCafeteriaServiceEnrollmentTermId == x.Id && y.CafeteriaServiceEnrollmentWeeklyScheduleTurnDetailId == week.Id),
                    //isAbsent = _context.UserCafeteriaEnrollmentTermDailyAssistances.Where(y => y.UserCafeteriaServiceEnrollmentTermId == x.Id && y.CafeteriaServiceEnrollmentWeeklyScheduleTurnDetailId == week.Id).Select(y => y.IsAbsent).FirstOrDefault(),
                })
                .ToListAsync();

            return data;
        }

        public async Task<List<HistoricCafeteriaAssistanceTemplate>> GetHistoricAssistance(Guid termId, string date, byte? type)
        {
            var query = _context.CafeteriaAssistances
                .Where(x => x.CafeteriaStudentManagment.InstitutionalRecordCategorizationByStudent.TermId == termId)
                .AsNoTracking();

            var data = await query
                .Select(x => new
                {
                    x.CafeteriaDayId,
                    x.CafeteriaStudentManagmentId,
                    x.IsAbsent,
                    UserName = x.CafeteriaStudentManagment.InstitutionalRecordCategorizationByStudent.Student.User.UserName,
                    UserFullName = x.CafeteriaStudentManagment.InstitutionalRecordCategorizationByStudent.Student.User.FullName,
                    CareerName = x.CafeteriaStudentManagment.InstitutionalRecordCategorizationByStudent.Student.Career.Name,
                    StartTime = x.CafeteriaDay.StartTime.ToDefaultTimeZone(),
                    EndTime = x.CafeteriaDay.EndTime.ToDefaultTimeZone()
                }).ToListAsync();

            var grouped = data
            .GroupBy(x => new { x.CafeteriaStudentManagmentId, x.UserFullName, x.CareerName , x.UserName})
            .Select(x => new HistoricCafeteriaAssistanceTemplate
            {
                CafeteriaStudentManagmentId = x.Key.CafeteriaStudentManagmentId,
                UserFullName = x.Key.UserFullName,
                CareerName = x.Key.CareerName,
                UserName = x.Key.UserName,
                AbsentCount = x.GroupBy(y => y.StartTime.Date).Count(z=>z.All(o=>o.IsAbsent))
            }).ToList();

            return grouped;
        }

        public async Task<List<CafeteriaAssistanceDetailTemplate>> GetAssistanceDetail(Guid studentId, string date)
        {
            var query = _context.CafeteriaAssistances
                .Where(x => x.CafeteriaStudentManagmentId == studentId)
                .AsNoTracking();


            if (!string.IsNullOrEmpty(date))
            {
                query = query.Where(x => ConvertHelpers.DatepickerToDatetime(date) == x.CafeteriaDay.StartTime.Date);
            }
            var data = await query
                .Select(x => new
                {
                    x.CafeteriaDayId,
                    x.CafeteriaStudentManagmentId,
                    x.IsAbsent,
                    UserName = x.CafeteriaStudentManagment.InstitutionalRecordCategorizationByStudent.Student.User.UserName,
                    UserFullName = x.CafeteriaStudentManagment.InstitutionalRecordCategorizationByStudent.Student.User.FullName,
                    CareerName = x.CafeteriaStudentManagment.InstitutionalRecordCategorizationByStudent.Student.Career.Name,
                    StartTime = x.CafeteriaDay.StartTime.ToDefaultTimeZone(),
                    EndTime = x.CafeteriaDay.EndTime.ToDefaultTimeZone()
                }).ToListAsync();

            var grouped = data
                .GroupBy(x => new { x.StartTime.Date, x.CafeteriaStudentManagmentId, x.UserFullName, x.CareerName, x.UserName })
                .Select(x => new CafeteriaAssistanceDetailTemplate
                {
                    Date = x.Key.Date.ToDateFormat(),
                    UserFullName = x.Key.UserFullName,
                    CareerName = x.Key.CareerName,
                    UserName = x.Key.UserName,
                    Assisted = x.Any(y => !y.IsAbsent)
                })
                .OrderByDescending(x => x.Date)
                .ToList();

            return grouped;
        }

    }
}
