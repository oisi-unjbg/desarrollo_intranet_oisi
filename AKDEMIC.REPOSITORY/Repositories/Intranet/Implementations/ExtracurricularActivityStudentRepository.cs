using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Intranet.Implementations
{
    public class ExtracurricularActivityStudentRepository : Repository<ExtracurricularActivityStudent>, IExtracurricularActivityStudentRepository
    {
        public ExtracurricularActivityStudentRepository(AkdemicContext context) : base(context)
        {
        }

        public override async Task<IEnumerable<ExtracurricularActivityStudent>> GetAll()
            => await _context.ExtracurricularActivityStudents
                .Include(x => x.Student.User)
                .Include(x => x.ExtracurricularActivity)
                .ToListAsync();

        public async Task<List<ExtracurricularActivityStudent>> GetAllByStudent(Guid studentId)
            => await _context.ExtracurricularActivityStudents.Where(x => x.StudentId == studentId)
            .Include(x => x.ExtracurricularActivity.ExtracurricularArea)
            .Include(x => x.Term)
            .ToListAsync();

        public async Task<object> GetDatatable(DataTablesStructs.SentParameters parameters, Guid? termId, string search)
        {
            Expression<Func<ExtracurricularActivityStudent, dynamic>> orderByPredicate = null;

            switch (parameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = (x) => x.Term.Name;
                    break;
                case "1":
                    orderByPredicate = (x) => x.Student.User.UserName;
                    break;
                case "2":
                    orderByPredicate = (x) => x.Student.User.FullName;
                    break;
                case "3":
                    orderByPredicate = (x) => x.ExtracurricularActivity.Code;
                    break;
                case "4":
                    orderByPredicate = (x) => x.ExtracurricularActivity.Name;
                    break;
                case "5":
                    orderByPredicate = (x) => x.ExtracurricularActivity.Credits;
                    break;
                default:
                    orderByPredicate = (x) => x.RegisterDate;
                    break;
            }

            var query = _context.ExtracurricularActivityStudents
                .AsNoTracking();

            //if (termId.HasValue)
            //    query = query.Where(x => x.ExtracurricularActivity.TermId == termId);

            if (!string.IsNullOrEmpty(search))
                query = query
                    .Where(x => x.Student.User.FullName.ToUpper().Contains(search.ToUpper())
                    || x.Student.User.UserName.ToUpper().Contains(search.ToUpper()));

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(parameters.OrderDirection, orderByPredicate)
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    id = x.Id,
                    credits = x.ExtracurricularActivity.Credits,
                    activityId = x.ExtracurricularActivityId,
                    activityCode = x.ExtracurricularActivity.Code,
                    activity = x.ExtracurricularActivity.Name,
                    studentId = x.StudentId,
                    name = x.Student.User.FullName,
                    code = x.Student.User.UserName,
                    date = x.EvaluationReportDate.ToLocalDateFormat(),
                    resolution = x.Resolution,
                    file = x.UrlFile,
                    termId = x.TermId,
                    term = x.Term.Name,
                    grade = x.Grade,
                })
                .ToListAsync();

            var recordsTotal = data.Count;

            return new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            };
        }
    }
}
