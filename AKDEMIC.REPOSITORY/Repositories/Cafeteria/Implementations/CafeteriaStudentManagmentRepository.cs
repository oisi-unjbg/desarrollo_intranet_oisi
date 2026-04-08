using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.ENTITIES.Models.InstitutionalWelfare;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.Cafeteria.Templates.CafeteriaStudentManagment;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Cafeteria.Implementations
{
    public class CafeteriaStudentManagmentRepository : Repository<CafeteriaStudentManagment>, ICafeteriaStudentManagmentRepository
    {
        public CafeteriaStudentManagmentRepository(AkdemicContext context) : base(context) { }
        public async Task<CafeteriaStudentManagment> FirstOrDefaultById(Guid id)
        {
            var result = await _context.CafeteriaStudentManagments.Where(x => x.Id == id).FirstOrDefaultAsync();
            return result;
        }

        public async Task<CafeteriaStudentManagment> FirstOrDefaultByUserId(string userId)
        {
            var result = await _context.CafeteriaStudentManagments.Where(x => x.InstitutionalRecordCategorizationByStudent.Student.UserId == userId).FirstOrDefaultAsync();
            return result;
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetAllStudentsByIdDatatable(DataTablesStructs.SentParameters sentParameters, Guid termId, string searchValue = null)
        {
            Expression<Func<CafeteriaStudentManagment, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.InstitutionalRecordCategorizationByStudent.Student.User.UserName);
                    break;
                case "1":
                    orderByPredicate = (x) => x.InstitutionalRecordCategorizationByStudent.Student.User.FullName;
                    break;
                case "2":
                    orderByPredicate = ((x) => x.InstitutionalRecordCategorizationByStudent.Student.Career.Name);
                    break;
                case "3":
                    orderByPredicate = ((x) => x.Status);
                    break;
                case "4":
                    orderByPredicate = ((x) => x.InstitutionalRecordCategorizationByStudent.Student.User.Document);
                    break;
                case "5":
                    orderByPredicate = ((x) => x.InstitutionalRecordCategorizationByStudent.Student.Observations.Where(y => y.StudentId == x.InstitutionalRecordCategorizationByStudent.StudentId).Select(y=>y.Type).First());
                    break;

            }

            var query = _context.CafeteriaStudentManagments
                .Where(x=>x.InstitutionalRecordCategorizationByStudent.TermId == termId).AsNoTracking();

            if (!string.IsNullOrEmpty(searchValue))
            {
                string searchTrim = searchValue.Trim();
                query = query.Where(x => x.InstitutionalRecordCategorizationByStudent.Student.User.UserName.ToUpper().Contains(searchTrim.ToUpper()) ||
                            x.InstitutionalRecordCategorizationByStudent.Student.User.PaternalSurname.ToUpper().Contains(searchTrim.ToUpper()) ||
                            x.InstitutionalRecordCategorizationByStudent.Student.User.MaternalSurname.ToUpper().Contains(searchTrim.ToUpper()) ||
                            x.InstitutionalRecordCategorizationByStudent.Student.User.Name.ToUpper().Contains(searchTrim.ToUpper()) ||
                            x.InstitutionalRecordCategorizationByStudent.Student.User.FullName.ToUpper().Contains(searchTrim.ToUpper()));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    x.Id,
                    x.InstitutionalRecordCategorizationByStudent.Student.User.UserName,
                    x.InstitutionalRecordCategorizationByStudent.Student.User.FullName,
                    CareerName = x.InstitutionalRecordCategorizationByStudent.Student.Career.Name,
                    x.Status,
                    StatusText = ConstantHelpers.CAFETERIA_STUDENT_MANAGMENT.VALUES.ContainsKey(x.Status) ?
                        ConstantHelpers.CAFETERIA_STUDENT_MANAGMENT.VALUES[x.Status] : "",
                    x.InstitutionalRecordCategorizationByStudent.Student.User.Document,
                    ExistReservation = x.InstitutionalRecordCategorizationByStudent.Student.EnrollmentReservations.Any(y=>y.StudentId == x.InstitutionalRecordCategorizationByStudent.StudentId && y.TermId == x.InstitutionalRecordCategorizationByStudent.TermId),
                    ReservationTypeText = x.InstitutionalRecordCategorizationByStudent.Student.EnrollmentReservations.Any(y => y.StudentId == x.InstitutionalRecordCategorizationByStudent.StudentId && y.TermId == x.InstitutionalRecordCategorizationByStudent.TermId) ?
                    "Reserva" : "",
                    ExistObservation = x.InstitutionalRecordCategorizationByStudent.Student.Observations.Any(y => y.StudentId == x.InstitutionalRecordCategorizationByStudent.StudentId && y.Type == ConstantHelpers.OBSERVATION_TYPES.WITHDRAWN && y.TermId == x.InstitutionalRecordCategorizationByStudent.TermId),
                    ObservationTypeText = x.InstitutionalRecordCategorizationByStudent.Student.Observations.Any(y=>y.StudentId == x.InstitutionalRecordCategorizationByStudent.StudentId && y.Type == ConstantHelpers.OBSERVATION_TYPES.WITHDRAWN && y.TermId == x.InstitutionalRecordCategorizationByStudent.TermId) ?
                    ConstantHelpers.OBSERVATION_TYPES.VALUES[x.InstitutionalRecordCategorizationByStudent.Student.Observations.Where(y => y.StudentId == x.InstitutionalRecordCategorizationByStudent.StudentId && y.Type == ConstantHelpers.OBSERVATION_TYPES.WITHDRAWN && y.TermId == x.InstitutionalRecordCategorizationByStudent.TermId).Select(y => y.Type).First()] : "",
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

        public async Task DeleteByServiceTermId(Guid cafeteriaTermId)
        {
            var list = await _context.CafeteriaStudentManagments.ToListAsync();

            _context.CafeteriaStudentManagments.RemoveRange(list);

            await _context.SaveChangesAsync();

        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetHistoricInstituionalWelfareDatatable(DataTablesStructs.SentParameters sentParameters, Guid termId, byte? sisfohClasification = null, Guid? categorizationLevelId = null, Guid? careerId = null)
        {
            var query = _context.CafeteriaStudentManagments
                .Where(x => x.InstitutionalRecordCategorizationByStudent.TermId == termId).AsNoTracking();

            if (sisfohClasification != null)
            {
                query = query.Where(x => x.InstitutionalRecordCategorizationByStudent.SisfohClasification == sisfohClasification);
            }

            if (categorizationLevelId != null)
            {
                query = query.Where(x => x.InstitutionalRecordCategorizationByStudent.CategorizationLevelId == categorizationLevelId);
            }

            if (careerId != null)
            {
                query = query.Where(x => x.InstitutionalRecordCategorizationByStudent.Student.CareerId == careerId);
            }


            int recordsFiltered = await query.CountAsync();

            var data = await query
            .Skip(sentParameters.PagingFirstRecord)
            .Take(sentParameters.RecordsPerDraw)
            .Select(x => new
            {
                Id = x.Id,
                x.InstitutionalRecordCategorizationByStudent.StudentId,
                User = x.InstitutionalRecordCategorizationByStudent.Student.User.FullName,
                Email = x.InstitutionalRecordCategorizationByStudent.Student.User.Email,
                UserName = x.InstitutionalRecordCategorizationByStudent.Student.User.UserName,
                CategorizationName = x.InstitutionalRecordCategorizationByStudent.Student.InstitutionalRecordCategorizationByStudents.Select(y => y.CategorizationLevel.Name).FirstOrDefault(),
                FinalScore = x.InstitutionalRecordCategorizationByStudent.Student.InstitutionalRecordCategorizationByStudents.Select(y => y.StudentScore).FirstOrDefault(),
                CareerName = x.InstitutionalRecordCategorizationByStudent.Student.Career.Name,
                SisfohClasification = ConstantHelpers.INSTITUTIONAL_WELFARE_SURVEY.SISFOH.VALUES.ContainsKey(x.InstitutionalRecordCategorizationByStudent.SisfohClasification)? ConstantHelpers.INSTITUTIONAL_WELFARE_SURVEY.SISFOH.VALUES[x.InstitutionalRecordCategorizationByStudent.SisfohClasification] : "--",
                SisfohClasificationExists = String.IsNullOrEmpty(x.InstitutionalRecordCategorizationByStudent.SisfohConstancy),
                SisfohConstancy = x.InstitutionalRecordCategorizationByStudent.SisfohConstancy
            }).ToListAsync();

            int recordsTotal = data.Count;

            return new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetHistoricAssistanceDatatable(DataTablesStructs.SentParameters sentParameters, Guid termId, string date, byte? type, string searchValue = null)
        {
            var query = _context.CafeteriaStudentManagments
                .Where(x => x.InstitutionalRecordCategorizationByStudent.TermId == termId).AsNoTracking();

            var sideQuery = _context.CafeteriaTerms
                .Where(x => x.TermId == termId).AsNoTracking();

            var countTypes = 0;

            if(sideQuery.Any(x=>x.HasBreakfast))
            {
                countTypes = countTypes + 1;
            }

            if (sideQuery.Any(x => x.HasLunch))
            {
                countTypes = countTypes + 1;
            }

            if (sideQuery.Any(x => x.HasDinner))
            {
                countTypes = countTypes + 1;
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                var trimValue = searchValue.ToUpper().Trim();

                query = query.Where(x => x.InstitutionalRecordCategorizationByStudent.Student.User.FullName.ToUpper().Trim().Contains(trimValue));
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
            .Skip(sentParameters.PagingFirstRecord)
            .Take(sentParameters.RecordsPerDraw)
            .Select(x => new
            {
                Id = x.Id,
                UserFullName = x.InstitutionalRecordCategorizationByStudent.Student.User.FullName,
                CareerName = x.InstitutionalRecordCategorizationByStudent.Student.Career.Name,

            }).ToListAsync();

            int recordsTotal = data.Count;

            return new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };

        }

        public async Task<CafeteriaStudentManagmentTemplate> GetChildrenById(Guid id)
        {
            var query = _context.CafeteriaStudentManagments
                .Where(x=>x.Id == id).AsNoTracking();

            var result = await query
                .Select(x=> new CafeteriaStudentManagmentTemplate
                {
                    TermId = x.InstitutionalRecordCategorizationByStudent.TermId,
                    StudentId = x.InstitutionalRecordCategorizationByStudent.StudentId,
                }).FirstOrDefaultAsync();

            return result;
        }

        public async Task<bool> ExistInstitutionalStudent(Guid institutionalId)
        {
            var result = await _context.CafeteriaStudentManagments.AnyAsync(x => x.InstitutionalRecordCategorizationByStudentId == institutionalId);

            return result;
        }

    }
}
