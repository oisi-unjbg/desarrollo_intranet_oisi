using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.JobExchange.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.JobExchange.Templates;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.JobExchange.Implementations
{
    public class StudentGraduatedSurveyRepository : Repository<StudentGraduatedSurvey>, IStudentGraduatedSurveyRepository
    {
        public StudentGraduatedSurveyRepository(AkdemicContext context) : base(context) { }
        public async Task<DataTablesStructs.ReturnedData<object>> GetStudentGraduatedSurveyDatatable(DataTablesStructs.SentParameters sentParameters, Guid studentId, Guid? termId, string searchValue = null)
        {
            Expression<Func<StudentGraduatedSurvey, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.Term.Name); break;
                case "1":
                    orderByPredicate = ((x) => x.HasWorkingExperience); break;
                case "2":
                    orderByPredicate = ((x) => x.CurrentWork); break;
            }

            var query = _context.StudentGraduatedSurveys
                .Where(x => x.StudentId == studentId)
                .AsNoTracking();

            if (termId != null)
                query = query.Where(x => x.TermId == termId);

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    id = x.Id,
                    termName = x.Term.Name,
                    x.HasWorkingExperience,
                    x.CurrentWork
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

        public async Task<DataTablesStructs.ReturnedData<object>> GetAdminStudentGraduatedSurveyDatatable(DataTablesStructs.SentParameters sentParameters, Guid? termId, Guid? careerId = null, string searchValue = null)
        {
            Expression<Func<StudentGraduatedSurvey, dynamic>> orderByPredicate = null;
            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.Term.Name); break;
                case "1":
                    orderByPredicate = ((x) => x.Student.User.UserName); break;
                case "2":
                    orderByPredicate = ((x) => x.Student.User.PaternalSurname); break;
                case "3":
                    orderByPredicate = ((x) => x.Student.User.MaternalSurname); break;
                case "4":
                    orderByPredicate = ((x) => x.Student.User.Name); break;
                case "5":
                    orderByPredicate = ((x) => x.Student.Career.Name); break;
                case "6":
                    orderByPredicate = ((x) => x.HasWorkingExperience); break;
            }

            var query = _context.StudentGraduatedSurveys
                .AsNoTracking();

            if (termId != null)
                query = query.Where(x => x.TermId == termId);

            if (careerId != null)
                query = query.Where(x => x.Student.CareerId == careerId);

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Select(x => new
                {
                    id = x.Id,
                    termName = x.Term.Name,
                    x.Student.User.UserName,
                    x.Student.User.PaternalSurname,
                    x.Student.User.MaternalSurname,
                    x.Student.User.Name,
                    CareerName = x.Student.Career.Name,
                    x.HasWorkingExperience,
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

        public async Task<StudentGraduatedStaticSurveyInformationTemplate> GetInformation(Guid id)
        {
            var data = await _context.StudentGraduatedSurveys
                .Where(x => x.Id == id)
                .Select(x => new StudentGraduatedStaticSurveyInformationTemplate
                {
                    Id = x.Id,
                    StudentId = x.StudentId,
                    TermId = x.TermId,
                    TermName = x.Term.Name,
                    PaternalSurname = x.Student.User.PaternalSurname,
                    MaternalSurname = x.Student.User.MaternalSurname,
                    Name = x.Student.User.Name,
                    CivilStatus = ConstantHelpers.CIVIL_STATUS.VALUES.ContainsKey(x.Student.User.CivilStatus)
                        ? ConstantHelpers.CIVIL_STATUS.VALUES[x.Student.User.CivilStatus] : "",
                    DocumentType = ConstantHelpers.DOCUMENT_TYPES.VALUES.ContainsKey(x.Student.User.DocumentType)
                        ? ConstantHelpers.DOCUMENT_TYPES.VALUES[x.Student.User.DocumentType] : "",
                    Document = x.Student.User.Document,
                    Sex = ConstantHelpers.SEX.VALUES.ContainsKey(x.Student.User.Sex)
                        ? ConstantHelpers.SEX.VALUES[x.Student.User.Sex] : "",
                    BirthDay = x.Student.User.BirthDate.Day.ToString(),
                    BirthMonth = x.Student.User.BirthDate.Month.ToString(),
                    BirthYear = x.Student.User.BirthDate.Year.ToString(),
                    StudentDepartmentName = x.Student.User.Department == null ? "" : x.Student.User.Department.Name,
                    StudentProvinceName = x.Student.User.Province == null ? "" : x.Student.User.Province.Name,
                    StudentDistrictName = x.Student.User.District == null ? "" : x.Student.User.District.Name,
                    StudentPhoneNumber = x.Student.User.PhoneNumber,
                    StudentEmail = x.Student.User.Email,
                    UserName = x.Student.User.UserName,
                    CareerName = x.Student.Career.Name,
                    FacultyName = x.Student.Career.Faculty.Name,
                    AdmissionTermName = x.Student.AdmissionTerm.Name,
                    GraduationTermName = x.Student.GraduationTerm == null ? "" : x.Student.GraduationTerm.Name,
                    CompanyName = x.Company == null ? "" : x.Company.User.Name,
                    CompanyType = x.Company == null ? "" : x.Company.CompanyType.Name,
                    BirthDate = x.Student.User.BirthDate,
                    Age = "-",
                    StartDate = x.StartDate.ToDateFormat(),
                    Area = x.Area,
                    MainFunctions = x.MainFunctions,
                    CurrentWork = x.CurrentWork
                })
                .FirstOrDefaultAsync();

            return data;
        }
    }
}
