using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.Tutoring.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Claims;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.Tutoring.Implementations
{
    public class TutorTutoringStudentRepository : Repository<TutorTutoringStudent>, ITutorTutoringStudentRepository
    {
        public TutorTutoringStudentRepository(AkdemicContext context) : base(context)
        {
        }

        public async Task<bool> AnyByTutorIdAndTutoringStudentId(string tutorId, Guid tutoringStudentId, Guid term)
            => await _context.TutorTutoringStudents.AnyAsync(x => x.TutorId == tutorId && x.TutoringStudentStudentId == tutoringStudentId && x.TutoringStudentTermId == term);

        public async Task<bool> AnyByStudentId(Guid studentId)
            => await _context.TutorTutoringStudents.AnyAsync(x => x.TutoringStudent.StudentId == studentId);
        public async Task<bool> AnyByCoordinator(string userId)
            => await _context.TutorTutoringStudents.AnyAsync(x => x.Tutor.UserId == userId);
        public async Task<bool> AnyByTutor(string tutorId)
    => await _context.TutorTutoringStudents.AnyAsync(x => x.TutorId == tutorId);
        public async Task DeleteByTutorIdAndTutoringStudentId(string tutorId, Guid tutoringStudentId, Guid term)
        {
            var tutorTutoringStudent = await _context.TutorTutoringStudents.Where(x => x.TutorId == tutorId && x.TutoringStudentStudentId == tutoringStudentId && x.TutoringStudentTermId == term).FirstOrDefaultAsync();
            await base.Delete(tutorTutoringStudent);
        }

        public async Task<IEnumerable<TutorTutoringStudent>> GetByTutorId(string tutorId)
            => await _context.TutorTutoringStudents
                .Include(x => x.TutoringStudent.Student.User)
                .Where(x => x.TutorId == tutorId)
                .ToListAsync();

        public async Task<TutorTutoringStudent> GetByTutorIdAndTutoringStudentId(string tutorId, Guid tutoringStudentId)
            => await _context.TutorTutoringStudents.FindAsync(tutorId, tutoringStudentId);

        public async Task<IEnumerable<TutorTutoringStudent>> GetByTutoringStudentId(Guid tutoringStudentId)
            => await _context.TutorTutoringStudents
                .Include(x => x.Tutor.Career)
                .Include(x => x.Tutor.User)
                .Where(x => x.TutoringStudentStudentId == tutoringStudentId)
                .ToListAsync();

        public async Task<TutorTutoringStudent> GetByStudentId(Guid studentId)
            => await _context.TutorTutoringStudents
            .Include(x => x.Tutor).ThenInclude(x => x.User)
            .Where(x => x.TutoringStudent.StudentId == studentId).FirstOrDefaultAsync();

        public async Task<object> GetAllTutoringsChart(Guid? termId = null, ClaimsPrincipal user = null)
        {
            var query = _context.TutorTutoringStudents.AsNoTracking();
            var careersQuery = _context.Careers.AsNoTracking();

            if (user != null)
            {
                var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                if (user.IsInRole(ConstantHelpers.ROLES.QUALITY_COORDINATOR))
                {
                    query = query.Where(x => x.Tutor.Career.QualityCoordinatorId == userId);
                    careersQuery = careersQuery.Where(x => x.QualityCoordinatorId == userId);
                }
            }

            if (termId != null)
                query = query.Where(x => x.TutoringStudent.TermId == termId);

            var data = await careersQuery
                .Select(x => new
                {
                    x.Name,
                    Count = x.Tutors.Count(y => query.Any(z => z.TutorId == y.UserId))
                }).ToListAsync();

            var result = new
            {
                categories = data.Select(x => x.Name).ToList(),
                data = data.Select(x => x.Count).ToList()
            };

            return result;
        }

        public async Task<DataTablesStructs.ReturnedData<object>> GetTutorByTermDatatable(DataTablesStructs.SentParameters sentParameters, Guid? termId = null, ClaimsPrincipal user = null)
        {
            var query = _context.TutorTutoringStudents.AsNoTracking();

            if (user != null)
            {
                var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (user.IsInRole(ConstantHelpers.ROLES.QUALITY_COORDINATOR))
                {
                    query = query.Where(x => x.Tutor.Career.QualityCoordinatorId == userId);
                }
            }

            //TutoringStudentTermId = TermId , es lo mismo el problema esta en la config de la tabla
            if (termId != null)
            {
                query = query.Where(x => x.TutoringStudentTermId == termId);
            }

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .Select(x => new 
                {
                    x.TutorId,
                    x.TutoringStudentTermId,
                    TermName = x.TutoringStudent.Term.Name,
                })
                .Distinct()
                .GroupBy(x => new { x.TutoringStudentTermId , x.TermName })
                .Select(x => new
                {
                    TermName = x.Key.TermName,
                    Tutors = x.Count()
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
        public async Task<DataTablesStructs.ReturnedData<object>> GetTutorTutoringStudentDatatable(DataTablesStructs.SentParameters sentParameters, Guid? termId = null, Guid? careerId = null, string searchValue = null, ClaimsPrincipal user = null)
        {
            Expression<Func<TutorTutoringStudent, dynamic>> orderByPredicate = null;

            switch (sentParameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = ((x) => x.Tutor.User.FullName);
                    break;
                case "1":
                    orderByPredicate = ((x) => x.TutoringStudent.Term.Name);
                    break;
                case "2":
                    orderByPredicate = ((x) => x.TutoringStudent.Student.User.FullName);
                    break;
                case "3":
                    orderByPredicate = ((x) => x.TutoringStudent.Student.User.Document);
                    break;
                case "4":
                    orderByPredicate = ((x) => x.TutoringStudent.Student.User.UserName);
                    break;
                case "5":
                    orderByPredicate = ((x) => x.TutoringStudent.Student.Career.Name);
                    break;
                case "6":
                    orderByPredicate = ((x) => x.TutoringStudent.Student.CurrentAcademicYear);
                    break;
                case "7":
                    orderByPredicate = ((x) => x.TutoringStudent.Student.AdmissionTerm.Name);
                    break;
                case "8":
                    orderByPredicate = ((x) => x.TutoringStudent.Student.User.Email);
                    break;
                case "9":
                    orderByPredicate = ((x) => x.TutoringStudent.Student.User.PhoneNumber);
                    break;
            }

            var query = _context.TutorTutoringStudents.AsNoTracking();

            if (termId != null)
                query = query.Where(x => x.TutoringStudent.TermId == termId);

            if (user != null)
            {
                var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (user.IsInRole(ConstantHelpers.ROLES.TUTORING_FACULTY_COORDINATOR))
                {
                    var facultiesId = await _context.TutoringFacultyCoordinators
                        .Where(x => x.UserId == userId)
                        .Select(x => x.FacultyId)
                        .Distinct()
                        .ToListAsync();

                    var careersId = await _context.Careers
                        .Where(x => facultiesId.Any(y => y == x.FacultyId))
                        .Select(x => x.Id)
                        .Distinct()
                        .ToListAsync();

                    query = query.Where(x => careersId.Any(y => y == x.TutoringStudent.Student.CareerId));
                }
            }

            if (careerId != null)
                query = query.Where(x => x.TutoringStudent.Student.CareerId == careerId);


            if (!string.IsNullOrEmpty(searchValue))
                query = query
                    .Where(x => x.TutoringStudent.Student.User.FullName.ToUpper().Contains(searchValue.ToUpper())
                            || x.TutoringStudent.Student.User.UserName.ToUpper().Contains(searchValue.ToUpper()));

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderByCondition(sentParameters.OrderDirection, orderByPredicate)
                .Skip(sentParameters.PagingFirstRecord)
                .Take(sentParameters.RecordsPerDraw)
                .Select(x => new
                {
                    studentId = x.TutoringStudent.StudentId,
                    termId = x.TutoringStudent.TermId,
                    tutorFullName = x.Tutor.User.FullName,
                    termName = x.TutoringStudent.Term.Name,
                    studentFullName = x.TutoringStudent.Student.User.FullName,
                    document = x.TutoringStudent.Student.User.Document,
                    userName = x.TutoringStudent.Student.User.UserName,
                    currentAcademicYear = x.TutoringStudent.Student.CurrentAcademicYear,
                    admissionTerm = x.TutoringStudent.Student.AdmissionTerm.Name,
                    disapproved = x.TutoringStudent.Student.StudentSections.Any(y => y.Section.CourseTerm.TermId == x.TutoringStudent.TermId && y.Try == 2),
                    risk = x.TutoringStudent.Student.StudentSections.Any(y => y.Section.CourseTerm.TermId == x.TutoringStudent.TermId && y.Try > 2),
                    email = x.TutoringStudent.Student.User.Email,
                    phoneNumber = x.TutoringStudent.Student.User.PhoneNumber,
                    career = x.TutoringStudent.Student.Career.Name
                }).ToListAsync();

            return new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsFiltered
            };
        }

        public async Task<object> GetTutorByTermChart(Guid? termId = null, ClaimsPrincipal user = null)
        {
            var query = _context.TutorTutoringStudents.AsNoTracking();

            if (user != null)
            {
                var userId = user.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (user.IsInRole(ConstantHelpers.ROLES.QUALITY_COORDINATOR))
                {
                    query = query.Where(x => x.Tutor.Career.QualityCoordinatorId == userId);
                }
            }

            if (termId != null) query = query.Where(x => x.TutoringStudentTermId == termId);

            var data = await _context.Terms
                .Select(x => new
                {
                    Name = x.Name,
                    Count = query.Where(y => y.TutoringStudentTermId == x.Id).Select(y => y.TutorId).Distinct().Count()
                }).ToListAsync();

            var result = new
            {
                categories = data.Select(x => x.Name).ToList(),
                data = data.Select(x => x.Count).ToList()
            };

            return result;
        }

        public async Task<object> GetTutorsByTutoringStudent(Guid studentId, Guid termId)
        {
            var result = await _context.TutorTutoringStudents
                .Where(x => x.TutoringStudent.TermId == termId && x.TutoringStudent.StudentId == studentId)
                .Select(x => new
                {
                    id = x.TutorId,
                    text = x.Tutor.User.FullName
                })
                .ToListAsync();

            return result;
        }
    }
}
