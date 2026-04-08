using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Intranet.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Intranet.Implementations
{
    public class DeferredExamStudentCorrectionRepository : Repository<DeferredExamStudentCorrection>, IDeferredExamStudentCorrectionRepository
    {
        public DeferredExamStudentCorrectionRepository(AkdemicContext context) : base(context) { }

        public async Task<IEnumerable<DeferredExamStudentCorrection>> GetAll(string teacherId, Guid termId)
            => await _context.DeferredExamStudentCorrections
            .Where(x => x.TeacherId == teacherId && x.DeferredExamStudent.DeferredExam.Section.CourseTerm.TermId == termId)
            .Include(x => x.DeferredExamStudent.DeferredExam.Section.CourseTerm.Course)
            .Include(x => x.DeferredExamStudent.Student.User)
            .ToListAsync();

        public async Task<DataTablesStructs.ReturnedData<object>> GetDataTable(DataTablesStructs.SentParameters sentParameters, Guid? termId = null, string searchValue = null, ClaimsPrincipal user = null)
        {
            var query = _context.DeferredExamStudentCorrections.AsNoTracking();

            if (termId.HasValue)
                query = query.Where(x => x.DeferredExamStudent.DeferredExam.Section.CourseTerm.TermId == termId.Value);

            if (user != null)
            {
                var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (user.IsInRole(ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR))
                    query = query.Where(x => x.Teacher.Teachers.Any(y => y.AcademicDepartment.AcademicDepartmentDirectorId == userId));

                if (user.IsInRole(ConstantHelpers.ROLES.CAREER_DIRECTOR))
                    query = query.Where(x => x.DeferredExamStudent.DeferredExam.Section.CourseTerm.Course.AcademicYearCourses.Any(y => y.Curriculum.Career.CareerDirectorId == userId));
            }

            if (!string.IsNullOrEmpty(searchValue))
            {
                query = query.Where(x => x.DeferredExamStudent.Student.User.UserName.ToUpper().Contains(searchValue.ToUpper()) ||
                                         x.DeferredExamStudent.Student.User.FullName.ToUpper().Contains(searchValue.ToUpper()) ||
                                         x.DeferredExamStudent.DeferredExam.Section.CourseTerm.Course.Code.ToUpper().Contains(searchValue.ToUpper()) ||
                                         x.DeferredExamStudent.DeferredExam.Section.CourseTerm.Course.Name.ToUpper().Contains(searchValue.ToUpper()));

            }

            var recordsTotal = await query.CountAsync();

            var data = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    x.UpdatedBy,
                    CreatedAt = x.CreatedAt.ToLocalDateTimeFormat(),
                    x.DeferredExamStudent.Student.User.UserName,
                    x.DeferredExamStudent.Student.User.FullName,
                    CourseCode = x.DeferredExamStudent.DeferredExam.Section.CourseTerm.Course.Code,
                    CourseName = x.DeferredExamStudent.DeferredExam.Section.CourseTerm.Course.Name,
                    x.Status,
                    x.FilePath,
                    x.NewGrade,
                    x.Observations,
                    Teacher = x.Teacher.FullName,
                    x.OldGrade,
                    termActive = x.DeferredExamStudent.DeferredExam.Section.CourseTerm.Term.Status == ConstantHelpers.TERM_STATES.ACTIVE
                })
                .ToListAsync();

            var recordsFiltered = data.Count;

            return new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsTotal,
                RecordsTotal = recordsTotal
            };
        }
    }
}
