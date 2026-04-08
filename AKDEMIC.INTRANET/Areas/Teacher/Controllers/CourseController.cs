using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.INTRANET.Helpers;
using AKDEMIC.INTRANET.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using System;
using AKDEMIC.CORE.Services;
using AKDEMIC.INTRANET.Areas.Teacher.Models.CourseViewModels;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.REPOSITORY.Data;
using Microsoft.EntityFrameworkCore;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.SERVICE.Services.TeachingManagement.Implementations;

namespace AKDEMIC.INTRANET.Areas.Teacher.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
    [Area("Teacher")]
    [Route("profesor/cursos")]
    public class CourseController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ICourseService _courseService;
        private readonly ICourseComponentService _courseComponentService;
        private readonly ICourseTermService _courseTermService;
        private readonly IUserService _userService;
        private readonly IGradeService _gradeService;
        private readonly IConfigurationService _configurationService;
        private readonly ICourseUnitService _courseUnitService;
        private readonly AkdemicContext _context;
        private readonly IStudentSectionService _studentSectionService;
        private readonly ISectionService _sectionService;
        private readonly IEvaluationService _evaluationService;
        private readonly IUnitActivityService _unitActivityService;
        private readonly IUnitResourceService _unitResourceService;
        private readonly ITermService _termService;
        private readonly ICourseSyllabusService _courseSyllabusService;

        public CourseController(
            IDataTablesService dataTablesService,
            ICourseService courseService,
            ICourseComponentService courseComponentService,
            ICourseTermService courseTermService,
            IUserService userService,
            IGradeService gradeService,
            IConfigurationService configurationService,
            ICourseUnitService courseUnitService,
            AkdemicContext context,
            IStudentSectionService studentSectionService,
            ISectionService sectionService,
            IEvaluationService evaluationService,
            IUnitActivityService unitActivityService,
            IUnitResourceService unitResourceService,
            ITermService termService,
            ICourseSyllabusService courseSyllabusService
            )
        {
            _dataTablesService = dataTablesService;
            _courseService = courseService;
            _courseComponentService = courseComponentService;
            _courseTermService = courseTermService;
            _userService = userService;
            _gradeService = gradeService;
            _configurationService = configurationService;
            _courseUnitService = courseUnitService;
            _context = context;
            _studentSectionService = studentSectionService;
            _sectionService = sectionService;
            _evaluationService = evaluationService;
            _unitActivityService = unitActivityService;
            _unitResourceService = unitResourceService;
            _termService = termService;
            _courseSyllabusService = courseSyllabusService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get-courses-datatable")]
        public async Task<IActionResult> GetCoursesDataTable(Guid termId)
        {
            var user = await _userService.GetUserByClaim(User);
            var parameters = _dataTablesService.GetSentParameters();

            var query = _context.CourseTerms
                .Where(x => x.TermId == termId && x.Sections.Any(y => y.TeacherSections.Any(z => z.TeacherId == user.Id)))
                .AsNoTracking();

            int recordsFiltered = await query.CountAsync();

            var data = await query
                .OrderBy(x => x.Course.Code)
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    x.CourseId,
                    x.TermId,
                    x.Course.Code,
                    x.Course.Name,
                    SyllabusUrl = _context.SyllabusTeachers.Where(y => y.CourseTerm.CourseId == x.CourseId && y.CourseTerm.TermId == x.TermId && !string.IsNullOrEmpty(y.Url)).Select(y => y.Url).FirstOrDefault()
                })
                .ToArrayAsync();

            int recordsTotal = data.Count();

            return Ok(new
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsFiltered,
                RecordsTotal = recordsTotal
            });
        }

        #region Actividades

        [HttpGet("{courseId}/periodo/{termId}/configuracion")]
        public async Task<IActionResult> CourseSettings(Guid courseId, Guid termId)
        {
            var user = await _userService.GetUserByClaim(User);
            var course = await _courseService.GetAsync(courseId);
            var term = await _termService.Get(termId);
            var courseTerm = await _courseTermService.GetByFilters(course.Id, termId);

            var model = new CourseSettingsViewModel
            {
                CourseId = course.Id,
                TermId = termId,
                CourseFullName = course.FullName,
                TermName = term.Name,
                TheoricalHours = course.TheoreticalHours,
                VirtualHours = course.VirtualHours,
                PracticalHours = course.PracticalHours,
                SeminarHours = course.SeminarHours,
                CourseComponentId = course.CourseComponentId,
            };

            if (courseTerm != null && !string.IsNullOrEmpty(courseTerm.CoordinatorId))
            {
                var coordinator = await _userService.Get(courseTerm.CoordinatorId);
                model.Coordinator = coordinator.FullName;
                model.CanEdit = courseTerm.CoordinatorId == user.Id;
            }

            return View(model);
        }

        [HttpPost("configuracion/actualizar")]
        public async Task<IActionResult> CourseSettingsUpdate(CourseSettingsViewModel model)
        {
            var course = await _courseService.GetAsync(model.CourseId);
            var courseTerm = await _courseTermService.GetByFilters(model.CourseId, model.TermId);
            var courseSyllabus = await _courseSyllabusService.GetByCourseIdAndTermId(model.CourseId, model.TermId);

            course.CourseComponentId = model.CourseComponentId;

            if (courseSyllabus != null)
            {
                var courseComponents = await _courseComponentService.GetAsync(model.CourseComponentId);
                var currentCourseUnits = await _courseUnitService.GetAllBySyllabusId2(courseSyllabus.Id);
                if (currentCourseUnits.Count() != courseComponents.QuantityOfUnits)
                {

                    if (currentCourseUnits.Count() < courseComponents.QuantityOfUnits)
                    {
                        for (int i = currentCourseUnits.Count() + 1; i <= courseComponents.QuantityOfUnits; i++)
                        {
                            var unit = new CourseUnit
                            {
                                Name = $"UNIDAD {i}",
                                Number = (byte)i,
                                WeekNumberStart = 0,
                                WeekNumberEnd = 0,
                                CourseSyllabusId = courseSyllabus.Id
                            };

                            await _courseUnitService.InsertAsync(unit);
                        }
                    }
                    else
                    {
                        var numberUnitsTodelete = currentCourseUnits.Count() - courseComponents.QuantityOfUnits;
                        var unitToDelete = currentCourseUnits.OrderByDescending(x => x.Number).ToArray();

                        for (int i = 0; i < numberUnitsTodelete; i++)
                        {
                            var unit = unitToDelete[i];

                            var anyEvaluation = await _context.CourseUnits.Where(x => x.CourseSyllabusId == courseSyllabus.Id && x.Id == unit.Id).AnyAsync(x => x.Evaluations.Count() > 0);
                            var anyActivity = await _context.CourseUnits.Where(x => x.CourseSyllabusId == courseSyllabus.Id && x.Id == unit.Id).AnyAsync(x => x.UnitActivities.Count() > 0);
                            var anyUnitResource = await _context.CourseUnits.Where(x => x.CourseSyllabusId == courseSyllabus.Id && x.Id == unit.Id).AnyAsync(x => x.UnitResources.Count() > 0);
                            var anyContent = await _context.CourseUnits.Where(x => x.CourseSyllabusId == courseSyllabus.Id && x.Id == unit.Id).AnyAsync(x => x.Contents.Count() > 0);

                            if (anyEvaluation)
                                return BadRequest("No se puede cambiar la cantidad de unidades porque existen evaluaciones asociadas.");

                            if (anyActivity)
                                return BadRequest("No se puede cambiar la cantidad de unidades porque existen actividades asociadas.");

                            if (anyUnitResource)
                                return BadRequest("No se puede cambiar la cantidad de unidades porque existen recursos asociados.");

                            if (anyContent)
                                return BadRequest("No se puede cambiar la cantidad de unidades porque existen contenidos en aula asociados.");

                            _context.CourseUnits.Remove(unit);
                        }

                        await _context.SaveChangesAsync();
                    }
                }

                await _courseUnitService.UpdateUnitNumbers(courseSyllabus.Id);
            }

            await _courseService.UpdateAsync(course);
            return Ok();
        }

        [HttpGet("{courseId}/periodo/{termId}/unidades/get")]
        public async Task<IActionResult> CourseUnits(Guid courseId, Guid termId)
        {
            var result = await _courseUnitService.GetAllAsModelA(courseId, termId);
            var user = await _userService.GetUserByClaim(User);
            var courseTerm = await _courseTermService.GetByFilters(courseId, termId);

            var model = new CourseSettingsViewModel();

            if (courseTerm != null && !string.IsNullOrEmpty(courseTerm.CoordinatorId))
            {
                var coordinator = await _userService.Get(courseTerm.CoordinatorId);
                model.Coordinator = coordinator.FullName;
                model.CanEdit = courseTerm.CoordinatorId == user.Id;
            }

            model.CourseUnits = result.Select(
                   x => new CourseUnitViewModel
                   {
                       Id = x.Id,
                       Name = x.Name,
                       Number = x.Number,
                       CourseSylabusId = x.SylabusId,
                       WeekNumberEnd = x.WeekNumberEnd,
                       AcademicProgressPercentage = x.AcademicProgressPercentage,
                       WeekNumberStart = x.WeekNumberStart,
                       Activities = x.UnitActivities != null ? x.UnitActivities.Select(
                               y => new CourseUnitActivityViewModel
                               {
                                   Id = y.Id,
                                   CourseUnitId = y.CourseUnitId,
                                   Name = y.Name,
                                   Order = y.Order,
                                   Week = y.Week
                               }
                           ).ToList() : null,
                       Resources = x.UnitResources != null ? x.UnitResources.Select(
                               y => new CourseUnitResourceViewModel
                               {
                                   Id = y.Id,
                                   Week = y.Week,
                                   Name = y.Name,
                                   CourseUnitId = y.CourseUnitId
                               }
                           ).ToList() : null
                   }
               ).OrderBy(x => x.Number).ToList();

            return PartialView("Partials/_CourseUnitsPartialView", model);
        }

        [HttpGet("unidades/get/{courseUnitId}")]
        public async Task<IActionResult> GetCourseUnit(Guid courseUnitId)
        {
            var courseUnit = await _courseUnitService.GetAsModelB(courseUnitId);
            return Ok(courseUnit);
        }

        [HttpPost("unidades/editar")]
        public async Task<IActionResult> UpdateCourseUnit(CourseUnitViewModel model)
        {
            var courseSyllabus = await _courseSyllabusService.GetAsync(model.CourseSylabusId);

            var term = await _termService.Get(courseSyllabus.TermId);
            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de un periodo académico finalizado.");

            var unit = await _courseUnitService.GetAsync(model.Id.Value);
            if (model.EquivalentUnits)
            {
                var units = await _context.CourseUnits.Where(x => x.CourseSyllabusId == unit.CourseSyllabusId && x.Id != unit.Id).ToListAsync();
                units.ForEach(x => x.AcademicProgressPercentage = 0);
                unit.AcademicProgressPercentage = 0;
            }
            else
            {
                var currentAcademicProgesPercentage = await _courseUnitService.GetTotalAcademicProgressPercentage(unit.CourseSyllabusId, model.Id.Value);
                if (model.AcademicProgressPercentage > (100 - currentAcademicProgesPercentage))
                    return BadRequest("El porcentaje total de las unidades no debe pasar el 100%");

                unit.AcademicProgressPercentage = model.AcademicProgressPercentage;
            }

            unit.Name = model.Name;
            unit.WeekNumberStart = model.WeekNumberStart;
            unit.WeekNumberEnd = model.WeekNumberEnd;

            var anotherUnit = await _courseUnitService.GetInDateRangeBySyllabus(model.WeekNumberStart, model.WeekNumberEnd, model.CourseSylabusId, model.Id);
            if (anotherUnit != null)
                return BadRequest($"La unidad se cruza con la unidad \"{anotherUnit.Name}\".");

            await _courseUnitService.UpdateAsync(unit);
            await _studentSectionService.RecalculateFinalGradeByCourseSyllabusId(unit.CourseSyllabusId);
            await _courseUnitService.UpdateUnitNumbers(unit.CourseSyllabusId);
            return Ok();
        }

        [HttpGet("unidades/actividades/get/{activityId}")]
        public async Task<IActionResult> GetCourseUnitActivity(Guid activityId)
        {
            var result = await _unitActivityService.GetAsModelA(activityId);
            return Ok(result);
        }

        [HttpPost("unidades/actividades/crear")]
        public async Task<IActionResult> CreateCourseUnitActivity(CourseUnitActivityViewModel model)
        {
            var term = await _context.CourseUnits.Where(x => x.Id == model.CourseUnitId).Select(x => x.CourseSyllabus.Term).FirstOrDefaultAsync();

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de un periodo académico finalizado.");

            var activity = new UnitActivity
            {
                Name = model.Name,
                Week = model.Week,
                CourseUnitId = model.CourseUnitId,
                Order = model.Order
            };

            await _unitActivityService.InsertAsync(activity);
            return Ok();
        }

        [HttpPost("unidades/actividades/editar")]
        public async Task<IActionResult> UpdateCourseUnitActivity(CourseUnitActivityViewModel model)
        {
            var term = await _context.CourseUnits.Where(x => x.Id == model.CourseUnitId).Select(x => x.CourseSyllabus.Term).FirstOrDefaultAsync();

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de un periodo académico finalizado.");

            var activity = await _unitActivityService.GetAsync(model.Id.Value);
            activity.Name = model.Name;
            activity.Order = model.Order;
            activity.Week = model.Week;

            await _unitActivityService.UpdateAsync(activity);
            return Ok();
        }

        [HttpPost("unidades/actividades/eliminar")]
        public async Task<IActionResult> DeleteCourseUnitActivity(Guid id)
        {
            var activity = await _unitActivityService.GetAsync(id);
            if (activity == null)
                return BadRequest($"No se encontró la actividad.");

            var courseUnit = await _courseUnitService.GetAsync(activity.CourseUnitId);
            var courseSyllabus = await _courseSyllabusService.GetAsync(courseUnit.CourseSyllabusId);
            var term = await _termService.Get(courseSyllabus.TermId);

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de periodos finalizados.");

            await _unitActivityService.DeleteAsync(activity);
            return Ok();
        }

        [HttpGet("unidades/recursos/get/{resourceId}")]
        public async Task<IActionResult> GetCourseUnitResource(Guid resourceId)
        {
            var result = await _unitResourceService.GetAsModelA(resourceId);
            return Ok(result);
        }

        [HttpPost("unidades/recursos/crear")]
        public async Task<IActionResult> CreateCourseUnitResource(CourseUnitResourceViewModel model)
        {
            var term = await _context.CourseUnits.Where(x => x.Id == model.CourseUnitId).Select(x => x.CourseSyllabus.Term).FirstOrDefaultAsync();

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de un periodo académico finalizado.");

            var resource = new UnitResource
            {
                Name = model.Name,
                Week = model.Week,
                CourseUnitId = model.CourseUnitId
            };

            await _unitResourceService.InsertAsync(resource);
            return Ok();
        }

        [HttpPost("unidades/recursos/editar")]
        public async Task<IActionResult> EditCourseUnitResource(CourseUnitResourceViewModel model)
        {
            var term = await _context.CourseUnits.Where(x => x.Id == model.CourseUnitId).Select(x => x.CourseSyllabus.Term).FirstOrDefaultAsync();

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de un periodo académico finalizado.");

            var resource = await _unitResourceService.GetAsync(model.Id.Value);
            resource.Name = model.Name;
            resource.Week = model.Week;

            await _unitResourceService.UpdateAsync(resource);
            return Ok();
        }

        [HttpPost("unidades/recursos/eliminar")]
        public async Task<IActionResult> DeleteCourseUnitResource(Guid id)
        {
            var resource = await _unitResourceService.GetAsync(id);
            if (resource == null)
                return BadRequest($"No se encontró el recurso.");

            var courseUnit = await _courseUnitService.GetAsync(resource.CourseUnitId);
            var courseSyllabus = await _courseSyllabusService.GetAsync(courseUnit.CourseSyllabusId);
            var term = await _termService.Get(courseSyllabus.TermId);

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de periodos finalizados.");

            await _unitResourceService.DeleteAsync(resource);
            return Ok();
        }

        #endregion

        #region Evaluaciones

        [HttpGet("{courseId}/periodo/{termId}/evaluaciones")]
        public async Task<IActionResult> CourseEvaluations(Guid courseId, Guid termId)
        {
            var courseTerm = await _courseTermService.GetByFilters(courseId, termId);
            var course = await _courseService.GetAsync(courseId);
            var user = await _userService.GetUserByClaim(User);
            var term = await _termService.Get(termId);

            var model = new CourseEvaluationViewModel
            {
                TermName = term.Name,
                CourseFullName = course.FullName,
                CourseId = courseId,
                TermId = termId,
            };

            if (courseTerm != null)
            {
                model.CanEdit = courseTerm.CoordinatorId == user.Id;
            }

            return View(model);
        }

        [HttpPost("evaluaciones/crear")]
        public async Task<IActionResult> CreateEvaluation(EvaluationViewModel model)
        {
            if (model.Percentage < 1 || model.Percentage > 100) return BadRequest("El porcentaje debe tener un valor entre 1 y 100");

            var courseTerm = await _courseTermService.GetByFilters(model.CourseId, model.TermId);
            var sections = await _sectionService.GetAllByCourseAndTerm(model.CourseId, model.TermId);
            var evaluationsByUnit = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_UNIT));

            if (courseTerm is null || !sections.Any())
                return BadRequest("No se puede agregar evaluaciones a un curso que no tiene secciones asignadas.");

            var course = await _courseService.GetAsync(model.CourseId);
            var term = await _termService.Get(model.TermId);

            var evaluations = await _evaluationService.GetAllByCourseTerm(courseTerm.Id);

            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede crear una Evaluación para un Periodo Académico finalizado.");

            if (evaluations.Any(x => x.Name.Equals(model.Name)))
                return BadRequest("Ya existe una Evaluación en el curso con el mismo nombre.");

            if (evaluationsByUnit)
            {
                if (evaluations.Where(x => x.CourseUnitId == model.CourseUnitId).Sum(x => x.Percentage) + model.Percentage > 100)
                    return BadRequest("El porcentaje dado sobrepasa el límite de 100% por unidad.");
            }

            var evaluation = new Evaluation
            {
                CourseTermId = courseTerm.Id,
                Name = model.Name,
                Percentage = model.Percentage,
                //Retrievable = model.Retrievable,
                Week = model.Week,
                Description = model.Description,
                EvaluationTypeId = model.EvaluationTypeId
            };

            if (model.CourseUnitId.HasValue)
                evaluation.CourseUnitId = model.CourseUnitId;

            await _evaluationService.InsertAsync(evaluation);
            await _studentSectionService.RecalculateFinalGradeByCourseTerm(evaluation.CourseTermId);

            return Ok();
        }

        [HttpPost("evaluaciones/editar")]
        public async Task<IActionResult> UpdateEvaluation(EvaluationViewModel model)
        {
            var courseTerm = await _courseTermService.GetByFilters(model.CourseId, model.TermId);
            var sections = await _sectionService.GetAllByCourseAndTerm(model.CourseId, model.TermId);
            var evaluationsByUnit = bool.Parse(await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.EVALUATIONS_BY_UNIT));

            if (courseTerm is null || !sections.Any())
                return BadRequest("No se puede editar evaluaciones a un curso que no tiene secciones asignadas.");

            var course = await _courseService.GetAsync(model.CourseId);
            var term = await _termService.Get(model.TermId);

            var evaluations = await _evaluationService.GetAllByCourseTerm(courseTerm.Id);

            if (courseTerm.Term.Status.Equals(ConstantHelpers.TERM_STATES.FINISHED))
                return BadRequest("No puede modificar una Evaluación para un Periodo Académico finalizado.");

            if (evaluationsByUnit)
            {
                if (evaluations.Where(x => !x.Id.Equals(model.Id) && x.CourseUnitId == model.CourseUnitId).Sum(x => x.Percentage) + model.Percentage > 100)
                    return BadRequest("El porcentaje dado sobrepasa el límite de 100% por unidad.");
            }

            var evaluation = await _evaluationService.Get(model.Id.Value);

            evaluation.Name = model.Name;
            evaluation.Percentage = model.Percentage;
            evaluation.EvaluationTypeId = model.EvaluationTypeId;

            if (!model.CourseUnitId.HasValue)
            {
                evaluation.CourseUnitId = null;
            }
            else
            {
                evaluation.CourseUnitId = model.CourseUnitId;
            }
            evaluation.Week = model.Week;
            evaluation.Description = model.Description;
            await _evaluationService.UpdateAsync(evaluation);
            await _studentSectionService.RecalculateFinalGradeByCourseTerm(evaluation.CourseTermId);
            return Ok();
        }

        [HttpPost("evaluaciones/eliminar")]
        public async Task<IActionResult> DeleteEvaluation(Guid id)
        {
            var gradesCount = await _gradeService.CountByFilter(evaluationId: id);

            if (gradesCount > 0)
                return BadRequest($"La evaluación tiene calificaciones relacionadas.");

            var temporalGrades = await _context.TemporalGrades.Where(x => x.EvaluationId == id).AnyAsync();

            if (temporalGrades)
                return BadRequest("La evaluación tiene notas temporales relacionadas.");

            var evaluation = await _evaluationService.Get(id);
            if (evaluation == null)
                return BadRequest($"No se pudo encontrar la evaluación con id '{id}'.");

            var courseTerm = await _courseTermService.GetAsync(evaluation.CourseTermId);
            var term = await _termService.Get(courseTerm.TermId);
            if (term.Status == ConstantHelpers.TERM_STATES.FINISHED)
                return BadRequest("No puede modificar información de periodos finalizados.");


            var gradeRegistrations = await _context.GradeRegistrations.Where(x => x.EvaluationId == id).ToListAsync();

            if (gradeRegistrations.Any() && gradesCount == 0 && !temporalGrades)
            {
                _context.GradeRegistrations.RemoveRange(gradeRegistrations);
            }

            await _evaluationService.DeleteAsync(evaluation);
            await _studentSectionService.RecalculateFinalGradeByCourseTerm(evaluation.CourseTermId);

            return Ok();
        }

        [HttpGet("{courseId}/periodo/{termId}/get-evaluaciones-datatable")]
        public async Task<IActionResult> GetEvaluationWeeks(Guid courseId, Guid termId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _evaluationService.GetEvaluationsDatatable(parameters, termId, courseId);
            return Ok(result);
        }

        #endregion


    }
}
