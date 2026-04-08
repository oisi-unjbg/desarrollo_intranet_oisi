using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.REPOSITORY.Base;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Interfaces;
using AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Templates.CareerCourseEquivalence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKDEMIC.REPOSITORY.Repositories.TeachingManagement.Implementations
{
    public class CareerCourseEquivalenceRepository : Repository<CareerCourseEquivalence>, ICareerCourseEquivalenceRepository
    {
        public CareerCourseEquivalenceRepository(AkdemicContext context) : base(context) { }

        public async Task<DataTablesStructs.ReturnedData<object>> GetCoursesDataTable(DataTablesStructs.SentParameters parameters, Guid? careerId, Guid? curriclumId, string search)
        {
            var query = _context.Courses.AsNoTracking();

            if (careerId.HasValue)
                query = query.Where(x => x.AcademicYearCourses.Any(y => y.Curriculum.CareerId == careerId));

            if (curriclumId.HasValue)
                query = query.Where(x => x.AcademicYearCourses.Any(y => y.CurriculumId == curriclumId));

            if (!string.IsNullOrEmpty(search))
            {
                search = search.ToLower().Trim();
                query = query.Where(x => x.Code.ToLower().Contains(search) || x.Name.ToLower().Contains(search));
            }

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Code,
                    CareerAndCurriculums = x.AcademicYearCourses.Select(y => $"{y.Curriculum.Career.Name} - {y.Curriculum.Code}").ToList()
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

        public async Task<DataTablesStructs.ReturnedData<object>> GetCourseEquivalenceDataTable(DataTablesStructs.SentParameters parameters, Guid courseId)
        {
            var query = _context.CareerCourseEquivalences.Where(x => x.CourseId == courseId).AsNoTracking();

            var recordsFiltered = await query.CountAsync();

            var data = await query
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    x.EquivalenceCoure.Code,
                    x.EquivalenceCoure.Name,
                    CareerAndCurriculums = x.EquivalenceCoure.AcademicYearCourses.Select(y => $"{y.Curriculum.Career.Name} - {y.Curriculum.Code}").ToList()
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

        public async Task<bool> Exist(Guid courseId, Guid equivalenceCoureId)
            => await _context.CareerCourseEquivalences.AnyAsync(x => x.CourseId == courseId && x.EquivalenceCoureId == equivalenceCoureId);

        public async Task<GenerateSectionResult> GenerateSections(Guid courseId)
        {
            var result = new GenerateSectionResult();

            var activeTerm = await _context.Terms.Where(x => x.Status == ConstantHelpers.TERM_STATES.ACTIVE).FirstOrDefaultAsync();

            var course = await _context.Courses.Where(x => x.Id == courseId).FirstOrDefaultAsync();

            var careerCourseEquivalence = await _context.CareerCourseEquivalences.Where(x => x.CourseId == courseId)
                .Select(x => x.EquivalenceCoureId)
                .ToListAsync();

            var primarySections = await _context.Sections
                .Where(x => x.CourseTerm.TermId == activeTerm.Id && x.CourseTerm.CourseId == courseId)
                .ToListAsync();

            if(!primarySections.Any())
            {
                result.Success = false;
                result.Message = $"El curso {course.FullName} no tiene secciones";
                return result;
            }

            var newSections = new List<Section>();

            foreach (var equivalenceCourseId in careerCourseEquivalence)
            {
                var courseTerm = await _context.CourseTerms.Where(x => x.TermId == activeTerm.Id && x.CourseId == equivalenceCourseId).FirstOrDefaultAsync();

                if (courseTerm == null)
                {
                    courseTerm = new ENTITIES.Models.Enrollment.CourseTerm
                    {
                        CourseId = courseId,
                        TermId = activeTerm.Id
                    };

                    await _context.CourseTerms.AddAsync(courseTerm);
                }

                var sections = await _context.Sections.Where(x => x.CourseTermId == courseTerm.Id).ToListAsync();

                var sectionsToAdd = primarySections.Where(x => !sections.Any(y => y.Code == x.Code))
                    .Select(x => new Section
                    {
                        CourseTermId = courseTerm.Id,
                        Vacancies = x.Vacancies,
                        Code = x.Code
                    })
                    .ToList();

                newSections.AddRange(sectionsToAdd);
            }

            await _context.Sections.AddRangeAsync(newSections);
            await _context.SaveChangesAsync();

            result.Success = true;
            result.Message = $"Se crearon {newSections.Count()} con éxito. {Environment.NewLine}";
            return result;
        }
    }
}
