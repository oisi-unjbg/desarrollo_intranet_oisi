using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Admin.ViewModels.TutoringStatsViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using AKDEMIC.TUTORING.ViewModels.TutoringStatsViewModels;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Org.BouncyCastle.Asn1.X509;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TUTORING_ADMIN + "," +
        CORE.Helpers.ConstantHelpers.ROLES.TUTORING_COORDINATOR + "," + ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN)]
    [Area("Admin")]
    [Route("admin/estadisticas")]
    public class TutoringStatsController : BaseController
    {
        private readonly ICareerService _careerService;
        private readonly ITutoringProblemService _tutoringProblemService;
        private readonly ITutorService _tutorService;
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutoringSessionService _tutoringSessionService;
        private readonly ITutoringSessionProblemService _tutoringSessionProblemService;
        private readonly ISupportOfficeService _supportOfficeService;
        private readonly ITutoringSessionStudentService _tutoringSessionStudentService;
        private readonly IViewRenderService _viewRenderService;
        private readonly IConverter _dinkConverter;
        private IHostingEnvironment _hostingEnvironment;
        private readonly IConfigurationService _configurationService;
        private readonly IAcademicDepartmentService _academicDepartmentService;
        public TutoringStatsController(
            ICareerService careerService,
            ITutoringProblemService tutoringProblemService,
            ITutorService tutorService,
            ITutoringStudentService tutoringStudentService,
            ITutoringSessionService tutoringSessionService,
            ITutoringSessionProblemService tutoringSessionProblemService,
            ISupportOfficeService supportOfficeService,
            ITutoringSessionStudentService tutoringSessionStudentService,
            IDataTablesService dataTablesService,
            ITermService termService,
            IViewRenderService viewRenderService,
            IConverter dinkConverter,
            IHostingEnvironment hostingEnvironment,
            IConfigurationService configurationService,
            IAcademicDepartmentService academicDepartmentService) : base(termService, dataTablesService)
        {
            _careerService = careerService;
            _tutoringProblemService = tutoringProblemService;
            _tutorService = tutorService;
            _tutoringStudentService = tutoringStudentService;
            _tutoringSessionService = tutoringSessionService;
            _tutoringSessionProblemService = tutoringSessionProblemService;
            _supportOfficeService = supportOfficeService;
            _tutoringSessionStudentService = tutoringSessionStudentService;
            _viewRenderService = viewRenderService;
            _dinkConverter = dinkConverter;
            _hostingEnvironment = hostingEnvironment;
            _configurationService = configurationService;
            _academicDepartmentService = academicDepartmentService;
        }

        /// <summary>
        /// Obtiene la vista inicial de estadisticas de tutoria
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var quantitySession = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.QUANTITY_TUTORING_SESSION));
            var greenPassPercentage = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.GREEN_PASS_PERCENTAGE));
            var yellowPassPercentage = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.YELLOW_PASS_PERCENTAGE));

            ViewBag.QuantitySession = quantitySession;
            ViewBag.GreenPassPercentage = greenPassPercentage;
            ViewBag.YellowPassPercentage = yellowPassPercentage;

            return View();
        }

        /// <summary>
        /// Obtiene la vista de estadisticas de escuela profesional
        /// </summary>
        /// <param name="id">Identificador de la escuela profesional</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("periodo/{termId}/escuela/{id}")]
        public async Task<IActionResult> SchoolStats(Guid id, Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var quantitySession = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.QUANTITY_TUTORING_SESSION));

            var career = await _careerService.Get(id);
            var term = await _termService.Get(termId);
            var model = new TutoringStatsSchoolViewModel
            {
                Id = career.Id,
                Name = career.Name,
                TermName = term.Name,
                TermId = term.Id
            };
            ViewBag.QuantitySession = quantitySession;
            return View(model);
        }

        /// <summary>
        /// Obtiene la vista de estadisticas de tutor  por escuela profesional, según filtros
        /// </summary>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("periodo/{termId}/escuela/{careerId}/tutor/{tutorId}")]
        public async Task<IActionResult> TutorStats(string tutorId, Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var tutor = await _tutorService.GetWithData(tutorId);
            var career = await _careerService.Get(tutor.CareerId);
            var term = await _termService.Get(termId);
            var model = new TutoringStatsTutorViewModel
            {
                Id = tutor.UserId,
                Name = tutor.User.FullName,
                CareerId = tutor.CareerId,
                CareerName = career.Name,
                TermName = term.Name,
                TermId = term.Id
            };
            return View(model);
        }

        /// <summary>
        /// Obtiene la vista de estadistica de oficina de apoyo según filtros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="supportOfficeId">Identificador de la oficina de apoyo</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("periodo/{termId}/oficina/{supportOfficeId}/tutorados")]
        public async Task<IActionResult> SupportOfficeStats(Guid termId, Guid supportOfficeId, Guid? careerId = null, string tutorId = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var term = await _termService.Get(termId);
            var supportOffice = await _supportOfficeService.Get(supportOfficeId);
            var tutor = !string.IsNullOrEmpty(tutorId) ? await _tutorService.GetWithData(tutorId) : null;
            var career = careerId.HasValue ? await _careerService.Get(careerId.Value) : null;
            var model = new TutoringStatsSupportOfficeViewModel
            {
                Id = supportOfficeId,
                Name = supportOffice?.Name,
                CareerName = career?.Name,
                TermName = term.Name,
                TutorName = tutor?.User?.FullName,
                CareerId = careerId,
                TutorId = tutorId
            };
            return View(model);
        }

        //CONTENIDO DE PRIMERA TABLA
        /// <summary>
        /// Obtiene el reporte de tutores por escuela profesional
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid termId, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }

            var result = await _tutorService.GetReportCountByCareer(termId, search);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la información de las estadisticas del escuelas profesionales según filtros
        /// </summary>
        /// <param name="id">Identificador de la escuela profesional</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("periodo/{termId}/escuela/{id}/get")]
        public async Task<IActionResult> GetSchoolStats(Guid id, Guid termId, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var tutors = await _tutorService.GetAllByCareerIdAndTermId(id, termId, search);
            var tutoringStudents = await _tutoringStudentService.GetAllWithInclude();
            var tutoringSessions = await _tutoringSessionService.GetAllWithInclude();
            var result = await Task.WhenAll(tutors.Select(async x => new
            {
                id = x.UserId,
                name = x.User.FullName,
                userName = x.User.UserName,
                email = x.User.Email,
                tutoringStudents = tutoringStudents.Where(i => i.Student.CareerId == id && i.TutorTutoringStudents.Any(tss => tss.TutorId == x.UserId && tss.TutoringStudentTermId == termId)).Count(),
                dataTutoringStudents = tutoringStudents.Where(i => i.Student.CareerId == id && i.TutorTutoringStudents.Any(tss => tss.TutorId == x.UserId && tss.TutoringStudentTermId == termId)).Sum(i => i.TimesUpdated),
                multipleSessions = tutoringSessions.Where(i => i.TutorId == x.UserId && i.TermId == termId && i.Tutor.CareerId == id && i.TutoringSessionStudents.Count() > 1 && i.EndTime < DateTime.UtcNow && i.IsDictated == true).Count(),
                groupSessions1 = await _tutoringSessionService.CountByTutorIdAndCareerIdAndTutoringStudentId(x.UserId, termId, id, null, true, true) >= 1 ? 1 : 0,
                groupSessions2 = await _tutoringSessionService.CountByTutorIdAndCareerIdAndTutoringStudentId(x.UserId, termId, id, null, true, true) >= 2 ? 1 : 0,
                groupSessions3 = await _tutoringSessionService.CountByTutorIdAndCareerIdAndTutoringStudentId(x.UserId, termId, id, null, true, true) >= 3 ? 1 : 0,

                singleSessions = tutoringSessions.Where(i => i.TutorId == x.UserId && i.TermId == termId && i.Tutor.CareerId == id && i.TutoringSessionStudents.Count() == 1 && i.EndTime < DateTime.UtcNow && i.IsDictated == true).Count(),
                referred = await _tutoringSessionService.CountReferredByTutorIdAndCareerIdAndTutoringStudentId(x.UserId, termId, id, null),
                attended = await _tutoringSessionService.CountAttendedByTutorIdAndCareerIdAndTutoringStudentId(x.UserId, termId, id, null)
            }).OrderBy(x => x.Result.userName));


            return Ok(result);
        }

        /// <summary>
        /// Obtiene las estadisticas de las tutorias asignadas a tutores según filtros
        /// </summary>
        /// <param name="careerId">Identificador de escuela profesional</param>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("periodo/{termId}/escuela/{careerId}/tutor/{tutorId}/get")]
        public async Task<IActionResult> GetTutorStats(Guid careerId, string tutorId, Guid termId, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var students = await _tutoringStudentService.GetAllAssignedToTutor(tutorId, search);
            var result = await Task.WhenAll(students.Select(async x => new
            {
                id = x.StudentId,
                name = x.Student.User.FullName,
                userName = x.Student.User.UserName,
                multipleSessions = _tutoringSessionService.CountByTutorIdAndCareerIdAndTutoringStudentId(tutorId, termId, careerId, x.StudentId, true, true).Result,
                career = x.Student.Career.Name,
                singleSessions = _tutoringSessionService.CountByTutorIdAndCareerIdAndTutoringStudentId(tutorId, termId, careerId, x.StudentId, false, true).Result,
                referred = _tutoringSessionService.CountReferredByTutorIdAndCareerIdAndTutoringStudentId(tutorId, termId, careerId, x.StudentId).Result,
                attended = _tutoringSessionService.CountAttendedByTutorIdAndCareerIdAndTutoringStudentId(tutorId, termId, careerId, x.StudentId).Result
            }).OrderBy(x => x.Result.userName));
            return Ok(result);
        }

        /// <summary>
        /// Obtiene un listado de las estadisticas de tutorias referidas según filtros
        /// </summary>
        /// <param name="careerId">Identificador de escuela profesional</param>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("periodo/{termId}/escuela/{careerId}/tutor/{tutorId}/referidos/get")]
        public async Task<IActionResult> GetTutorReferredStats(Guid careerId, string tutorId, Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringSessionStudentService.GetTutoringSessionStudentsDatatable(sentParameters, null, null, careerId, termId, tutorId);
            var newData = result.Data.Select(x => new
            {
                id = x.Id,
                picture = x.TutoringStudent.Student.User.Picture,
                studentId = x.TutoringStudentStudentId,
                sectionId = x.TutoringSessionId,
                name = x.TutoringStudent.Student.User.FullName,
                dni = x.TutoringStudent.Student.User.Dni,
                userName = x.TutoringStudent.Student.User.UserName,
                campus = x.TutoringStudent.Student.Campus.Name,
                career = x.TutoringStudent.Student.Career.Name,
                admissionTerm = x.TutoringStudent.Student.AdmissionTerm.Name,
                session = $"{x.TutoringSession.StartTime.ToLocalDateFormat()} {x.TutoringSession.StartTime.ToLocalTimeFormat()} - {x.TutoringSession.EndTime.ToLocalTimeFormat()}",
                location = $"{x.TutoringSession.Classroom.Description} | {x.TutoringSession.Classroom.Building.Name} | {x.TutoringSession.Classroom.Building.Campus.Name}",
                tutor = x.TutoringSession.Tutor.User.RawFullName,
                supportOffice = x.SupportOffice?.Name,
                datetime = x.SendTime?.ToLocalDateTimeFormat() ?? "---"
            }).ToList();
            var newResult = new DataTablesStructs.ReturnedData<object>
            {
                Data = newData,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = result.RecordsFiltered,
                RecordsTotal = result.RecordsTotal
            };
            return Ok(newResult);
        }


        //CONTENIDO DE CUARTA TABLA
        /// <summary>
        /// Obtiene una lista de los problemas en los tutorados
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="category">Indicador de la categoría del problema</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("problemas/get")]
        public async Task<IActionResult> GetProblems(Guid termId, byte? category = null, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var problems = await _tutoringProblemService.GetAllByCategoryNu(category, search);
            var tutoringSessionProblem = await _tutoringSessionProblemService.GetAllWithInclude();
            var result = await Task.WhenAll(problems.Select(async x => new
            {
                category = ConstantHelpers.TUTORING.PROBLEM_CATEGORIES.VALUES[x.Category],
                code = x.Code,
                description = x.Description,
                count = tutoringSessionProblem.Where(i => i.TutoringProblemId == x.Id && i.TutoringSession.TermId == termId).Count()
            }).OrderByDescending(x => x.Result.count));
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de los problemas en los tutorados por escuela profesional
        /// </summary>
        /// <param name="id">Identificador de la escuela profesional</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="category">Indicador de la categoría del problema</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("periodo/{termId}/escuela/{id}/problemas/get")]
        public async Task<IActionResult> GetSchoolProblems(Guid id, Guid termId, byte? category = null, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var problems = await _tutoringProblemService.GetAllByCategoryNu(category, search);
            var tutoringSessionProblem = await _tutoringSessionProblemService.GetAllWithInclude();
            var result = await Task.WhenAll(problems.Select(async x => new
            {
                category = ConstantHelpers.TUTORING.PROBLEM_CATEGORIES.VALUES[x.Category],
                code = x.Code,
                description = x.Description,
                count = tutoringSessionProblem.Where(i => i.TutoringProblemId == x.Id && i.TutoringSession.TermId == termId && i.TutoringSession.Tutor.CareerId == id).Count()
            }).OrderByDescending(x => x.Result.count));
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de los problemas en los tutorados por escuela profesional y por tutor
        /// </summary>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="category">Indicador de la categoría del problema</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("periodo/{termId}/escuela/{careerId}/tutor/{tutorId}/problemas/get")]
        public async Task<IActionResult> GetTutorProblems(Guid careerId, string tutorId, Guid termId, byte? category = null, string search = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var problems = await _tutoringProblemService.GetAllByCategoryNu(category, search);
            var tutoringSessionProblem = await _tutoringSessionProblemService.GetAllWithInclude();
            var result = await Task.WhenAll(problems.Select(async x => new
            {
                category = ConstantHelpers.TUTORING.PROBLEM_CATEGORIES.VALUES[x.Category],
                code = x.Code,
                description = x.Description,
                count = tutoringSessionProblem.Where(i => i.TutoringProblemId == x.Id && i.TutoringSession.TermId == termId && i.TutoringSession.Tutor.CareerId == careerId && i.TutoringSession.TutorId == tutorId).Count()
            }).OrderByDescending(x => x.Result.count));
            return Ok(result);
        }

        //CONTENIDO DE QUINTA TABLA
        /// <summary>
        /// Obtiene las estadisticas de las tutorias atendidas y referidas por oficinas de apoyo
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("oficina/get")]
        public async Task<IActionResult> GetOffice(Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var offices = await _supportOfficeService.GetAll();
            var tutoringSessionStudents = await _tutoringSessionStudentService.GetAllWithInclude();
            var result = await Task.WhenAll(offices.Select(async x => new
            {
                id = x.Id,
                supportOffice = x.Name,
                referred = tutoringSessionStudents.Where(i => i.SupportOfficeId.HasValue && i.TutoringSession.TermId == termId && i.SupportOfficeId == x.Id).Count(),
                attended = tutoringSessionStudents.Where(i => i.Attended && i.TutoringSession.TermId == termId && i.SupportOfficeId == x.Id).Count()
            }));
            return Ok(result.OrderByDescending(x => x.attended));
        }

        /// <summary>
        /// Obtiene las estadisticas de las tutorias atendidas y referidas por oficinas de apoyo y ecuela profesional
        /// </summary>
        /// <param name="termId">Identificador del periodo</param>
        /// <param name="id">Identificador de la escuela profesional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("periodo/{termId}/escuela/{id}/oficina/get")]
        public async Task<IActionResult> GetSchoolOffice(Guid termId, Guid id)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var offices = await _supportOfficeService.GetAll();
            var tutoringSessionStudents = await _tutoringSessionStudentService.GetAllWithInclude();
            var result = await Task.WhenAll(offices.Select(async x => new
            {
                id = x.Id,
                supportOffice = x.Name,
                referred = tutoringSessionStudents.Where(i => i.SupportOfficeId.HasValue && i.TutoringSession.TermId == termId && i.TutoringSession.Tutor.CareerId == id && i.SupportOfficeId == x.Id).Count(),
                attended = tutoringSessionStudents.Where(i => i.Attended && i.TutoringSession.TermId == termId && i.TutoringSession.Tutor.CareerId == id && i.SupportOfficeId == x.Id).Count()
            }));
            return Ok(result.OrderByDescending(x => x.attended));
        }

        /// <summary>
        /// Obtiene las estadisticas de las tutorias atendidas y referidas por oficinas de apoyo , ecuela profesional y el tutor
        /// </summary>
        /// <param name="termId">Identificador del periodo</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("periodo/{termId}/escuela/{careerId}/tutor/{tutorId}/oficina/get")]
        public async Task<IActionResult> GetTutorOffice(Guid termId, Guid careerId, string tutorId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var offices = await _supportOfficeService.GetAll();
            var tutoringSessionStudents = await _tutoringSessionStudentService.GetAllWithInclude();
            var result = await Task.WhenAll(offices.Select(async x => new
            {
                id = x.Id,
                supportOffice = x.Name,
                referred = tutoringSessionStudents.Where(i => i.SupportOfficeId.HasValue && i.TutoringSession.TutorId == tutorId && i.TutoringSession.TermId == termId && i.TutoringSession.Tutor.CareerId == careerId && i.SupportOfficeId == x.Id).Count(),
                attended = tutoringSessionStudents.Where(i => i.Attended && i.TutoringSession.TutorId == tutorId && i.TutoringSession.TermId == termId && i.TutoringSession.Tutor.CareerId == careerId && i.SupportOfficeId == x.Id).Count()
            }));
            return Ok(result.OrderByDescending(x => x.attended));
        }

        /// <summary>
        /// Obtiene una lista de tutorados por oficina y filtros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="supportOfficeId">Identificador de la oficina de soporte</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("periodo/{termId}/oficina/{supportOfficeId}/tutorados/get")]
        public async Task<IActionResult> GetTutoringStudentsByOffice(Guid termId, Guid supportOfficeId, Guid? careerId = null, string tutorId = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringSessionStudentService.GetTutoringSessionStudentsDatatable(sentParameters, null, supportOfficeId, careerId, termId, tutorId, true);
            var newData = result.Data.Select(x => new
            {
                id = x.Id,
                name = x.TutoringStudent.Student.User.FullName,
                dni = x.TutoringStudent.Student.User.Dni,
                userName = x.TutoringStudent.Student.User.UserName,
                campus = x.TutoringStudent.Student.Campus.Name,
                career = x.TutoringStudent.Student.Career.Name,
                admissionTerm = x.TutoringStudent.Student.AdmissionTerm.Name,
                session = $"{x.TutoringSession.StartTime.ToLocalDateFormat()} {x.TutoringSession.StartTime.ToLocalTimeFormat()} - {x.TutoringSession.EndTime.ToLocalTimeFormat()}",
                location = $"{x.TutoringSession.Classroom.Description} | {x.TutoringSession.Classroom.Building.Name} | {x.TutoringSession.Classroom.Building.Campus.Name}",
                tutor = x.TutoringSession.Tutor.User.RawFullName,
                datetime = x.SendTime?.ToLocalDateTimeFormat() ?? "---"
            }).ToList();
            var newResult = new DataTablesStructs.ReturnedData<object>
            {
                Data = newData,
                DrawCounter = sentParameters.DrawCounter,
                RecordsFiltered = result.RecordsFiltered,
                RecordsTotal = result.RecordsTotal
            };
            return Ok(newResult);
        }


        /// <summary>
        /// Obtiene una lista de tutores y tutorados según filtro
        /// </summary>
        /// <param name="careerId">Identifiacor de escuela profesional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("tutores-y-tutorados/get")]
        public async Task<IActionResult> GetTutorsAndTutoringStudents(Guid? careerId = null)
        {
            var result = new
            {
                tutors = await _tutorService.CountByCareerId(careerId),
                tutoringStudents = await _tutoringStudentService.CountByCareerIdAndTutorId(careerId)
            };
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la cantidad de tutorados individuales y multiples según filtros
        /// </summary>
        /// <param name="careerId">Identificador de escuela profesional</param>
        /// <param name="termId">Identificador del perido académico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("sesiones/get")]
        public async Task<IActionResult> GetTutoringSessions(Guid? careerId = null, Guid? termId = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var result = new
            {
                single = await _tutoringSessionService.CountByTutorIdAndCareerIdAndTutoringStudentId(null, termId, careerId, null, false, true),
                multiple = await _tutoringSessionService.CountByTutorIdAndCareerIdAndTutoringStudentId(null, termId, careerId, null, true, true)
            };
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las estadisticas de los problemas por categoría y escuela profesional
        /// </summary>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("problemas-por-categoria/get")]
        public async Task<IActionResult> GetProblemsByCategory(Guid? careerId = null)
        {

            var tutoringSessionProblem = await _tutoringSessionProblemService.GetAllWithInclude();
            var result = await Task.WhenAll(ConstantHelpers.TUTORING.PROBLEM_CATEGORIES.VALUES.Select(async x => new
            {
                name = x.Value,
                count = tutoringSessionProblem.Where(i => i.TutoringProblem.Category == x.Key).Count(),
            }));
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los tutores y tutorados por escuela profesional
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("tutores-y-tutorados-por-carrera/get")]
        public async Task<IActionResult> GetTutorsAndTutoringStudentsByCareer()
        {
            var result = await _careerService.GetCareerWithCountTutorAndTutorStudents();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene todas las sesiones de tutoría por escuela profesional
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("sesiones-por-carrera/get")]
        public async Task<IActionResult> GetTutoringSessionsByCareer(Guid? termId = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var careers = await _careerService.GetAll();
            var tutoringSessionService = await _tutoringSessionService.GetAllWithInclude();
            var result = await Task.WhenAll(careers.Select(async x => new
            {
                name = x.Code,
                longName = x.Name,
                single = tutoringSessionService.Where(i => i.TermId == termId && i.Tutor.CareerId == x.Id && i.TutoringSessionStudents.Count() == 1 && (i.EndTime < DateTime.UtcNow && i.IsDictated == true)).Count(),
                multiple = tutoringSessionService.Where(i => i.TermId == termId && i.Tutor.CareerId == x.Id && i.TutoringSessionStudents.Count() > 1 && (i.EndTime < DateTime.UtcNow && i.IsDictated == true)).Count()
            }));
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las sesiones individuales de tutorados por escuela profesional
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("sesiones-individiales-tutorados-por-carrera/get")]
        public async Task<IActionResult> GetIndividualTutoringSessionsAndTutoringStudentsByCareer(Guid? termId = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var careers = await _careerService.GetAll();
            var tutoringSessions = await _tutoringSessionService.GetAllWithInclude();
            var tutoringStudents = await _tutoringStudentService.GetAllWithInclude();
            var result = await Task.WhenAll(careers.Select(async x => new
            {
                name = x.Code,
                longName = x.Name,
                individualTutoringSessions = tutoringSessions.Where(i => i.TermId == termId && i.Tutor.CareerId == x.Id).Count(),
                tutoringStudents = tutoringStudents.Where(i => i.Student.CareerId == x.Id).Count()
            }));
            return Ok(result);
        }

        /// <summary>
        /// Obtiene las ultimas sesiones de tutorias según los filtros
        /// </summary>
        /// <param name="startTime">Fecha de inicio</param>
        /// <param name="endTime">Fecha de fin</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("ultimas-sesiones/get")]
        public async Task<IActionResult> GetLatestSessions(string startTime, string endTime, Guid? careerId, Guid? termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var startTimeDate = ConvertHelpers.DatepickerToDatetime(startTime);
            var endTimeDate = ConvertHelpers.DatepickerToDatetime(endTime);
            var durationInDays = (endTimeDate - startTimeDate).TotalDays;

            Thread.CurrentThread.CurrentCulture = new CultureInfo("es-ES");
            var result = durationInDays > 31
                ? await Task.WhenAll(Enumerable.Range(0, (int)durationInDays)
                    .Select(async x => new
                    {
                        name = startTimeDate.ToLocalDateFormat(),
                        single = await _tutoringSessionService.CountByDateRangeAndCareerId(startTimeDate, startTimeDate.AddDays(x), careerId, termId, false, true),
                        multiple = await _tutoringSessionService.CountByDateRangeAndCareerId(startTimeDate, startTimeDate.AddDays(x), careerId, termId, true, true)
                    }))
                : await Task.WhenAll(Enumerable.Range(0, (int)durationInDays)
                    .Select(async x => new
                    {
                        name = startTimeDate.ToLocalDateFormat(),
                        single = await _tutoringSessionService.CountByDateRangeAndCareerId(startTimeDate, startTimeDate.AddDays(x), careerId, termId, false, true),
                        multiple = await _tutoringSessionService.CountByDateRangeAndCareerId(startTimeDate, startTimeDate.AddDays(x), careerId, termId, true, true)
                    }));

            return Ok(result);
        }

        /// <summary>
        /// Obtiene las estadisticas de los problemas por sesiones de tutoría
        /// </summary>
        /// <param name="category">Indicador de la categoría del problema</param>
        /// <param name="problemId">Identificador del problema</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("sesiones-por-problema/get")]
        public async Task<IActionResult> GetSessionsProblems(byte? category = null, Guid? problemId = null, Guid? termId = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var careers = await _careerService.GetAll();
            var result = await Task.WhenAll(careers.Select(async x => new
            {
                name = x.Name,
                single = await _tutoringSessionProblemService.CountByTutoringProblemId(problemId, category, termId, x.Id, null, false),
                multiple = await _tutoringSessionProblemService.CountByTutoringProblemId(problemId, category, termId, x.Id, null, true)
            }));
            return Ok(result);
        }

        /// <summary>
        /// Obtiene una lista de los tutorados referidos según los filtros
        /// </summary>
        /// <param name="seid">Identificador de la sesión de tutoría</param>
        /// <param name="stid">Identificador del estudiante</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("tutorado-referido/{seid}/get/{stid}")]
        public async Task<IActionResult> Get(Guid seid, Guid stid)
        {
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringSessionStudentService.GetWithData(seid, stid);
            var newData = result.Select(x => new
            {
                id = x.Id,
                picture = x.TutoringStudent.Student.User.Picture,
                studentId = x.TutoringStudentStudentId,
                sectionId = x.TutoringSessionId,
                name = x.TutoringStudent.Student.User.FullName,
                dni = x.TutoringStudent.Student.User.Dni,
                userName = x.TutoringStudent.Student.User.UserName,
                campus = x.TutoringStudent.Student.Campus.Name,
                career = x.TutoringStudent.Student.Career.Name,
                admissionTerm = x.TutoringStudent.Student.AdmissionTerm.Name,
                session = $"{x.TutoringSession.StartTime.ToLocalDateFormat()} {x.TutoringSession.StartTime.ToLocalTimeFormat()} - {x.TutoringSession.EndTime.ToLocalTimeFormat()}",
                location = $"{x.TutoringSession.Classroom.Description} | {x.TutoringSession.Classroom.Building.Name} | {x.TutoringSession.Classroom.Building.Campus.Name}",
                tutor = x.TutoringSession.Tutor.User.FullName,
                supportOffice = x.SupportOffice?.Name,
                supportOfficeId = x.SupportOffice.Id,
                datetime = x.SendTime?.ToLocalDateTimeFormat() ?? "---",
                observations = x.TutoringSession.Observations
            }).ToList();
            var newResult = new DataTablesStructs.ReturnedData<object>
            {
                Data = newData,
                DrawCounter = sentParameters.DrawCounter
            };
            return Ok(newResult);
        }

        /// <summary>
        /// Obtiene una lista de los problemas registrados en la sesión de tutoría
        /// </summary>
        /// <param name="id">Identificador de la sesión de tutoría</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("{id}/problemas/get")]
        public async Task<IActionResult> GetProblemss(Guid id)
        {
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringSessionProblemService.GetTutoringSessionProblemsDatatable(sentParameters, null, id);
            var newData = result.Data.Select(x => new
            {
                id = x.Id,
                code = x.TutoringProblem.Code,
                category = ConstantHelpers.TUTORING.PROBLEM_CATEGORIES.VALUES[x.TutoringProblem.Category],
                description = x.TutoringProblem.Description
            }).ToList();
            var newResult = new DataTablesStructs.ReturnedData<object>
            {
                Data = newData,
                DrawCounter = result.DrawCounter,
                RecordsTotal = result.RecordsTotal,
                RecordsFiltered = result.RecordsFiltered
            };
            return Ok(newResult);
        }

        /// <summary>
        /// Obtiene las estadisticas de tutorias por escuela profesional
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un archivo PDF</returns>
        [HttpGet("{termId}/pdf-career-stats")]
        public async Task<IActionResult> ExportPdfCareersStats(Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }

            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();
            var quantitySession = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.QUANTITY_TUTORING_SESSION));
            var result = await _tutorService.GetReportStatsByCareerPDF(termId);

            var model = new TUTORING.ViewModels.TemplatesViewModels.ExportPdfCareersViewModel()
            {
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                QuantitySession = quantitySession,
                Result = result
            };

            model.TotalTutors = model.Result.Sum(x => x.Tutors);
            model.TotalDataTutors = model.Result.Sum(x => x.DataTutors);
            model.TotalTutoringStudents = model.Result.Sum(x => x.TutoringStudents);
            model.TotalDataTutoringStudents = model.Result.Sum(x => x.DataTutoringStudents);
            model.TotalSingleSessions = model.Result.Sum(x => x.SingleSessions);
            model.TotalGroupSessions1 = model.Result.Sum(x => x.GroupSessions1);
            model.TotalGroupSessions2 = model.Result.Sum(x => x.GroupSessions2);
            model.TotalGroupSessions3 = model.Result.Sum(x => x.GroupSessions3);
            model.TotalGroupSessions4 = model.Result.Sum(x => x.GroupSessions4);
            model.TotalGroupSessions5 = model.Result.Sum(x => x.GroupSessions5);
            model.TotalGroupSessions6 = model.Result.Sum(x => x.GroupSessions6);
            model.TotalGroupSessions7 = model.Result.Sum(x => x.GroupSessions7);

            model.TotalGroupSessions8 = model.Result.Sum(x => x.GroupSessions8);
            model.TotalGroupSessions9 = model.Result.Sum(x => x.GroupSessions9);
            model.TotalGroupSessions10 = model.Result.Sum(x => x.GroupSessions10);
            model.TotalGroupSessions11 = model.Result.Sum(x => x.GroupSessions11);
            model.TotalGroupSessions12 = model.Result.Sum(x => x.GroupSessions12);
            model.TotalGroupSessions13 = model.Result.Sum(x => x.GroupSessions13);

            model.TotalReferred = model.Result.Sum(x => x.Referred);
            model.TotalAttended = model.Result.Sum(x => x.Attended);

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/StatsCareer.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\pages\pdf\statsreport.css");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                    UserStyleSheet = cssPath,
                    EnableJavascript = true
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene el reporte de los tutores por escuela profesional
        /// </summary>
        /// <param name="id">Identificador de la escuela profesional</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un reporte en formato PDF</returns>
        [HttpGet("periodo/{termId}/escuela/{id}/pdf-tutor-stats")]
        public async Task<IActionResult> ExportPdfTutorStats(Guid id, Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var tutorData = await _tutorService.GetReportStatsByTutorsPDF(termId, id);
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();
            var career = await _careerService.Get(id);
            var term = await _termService.Get(termId);
            var quantitySession = int.Parse(await _configurationService.GetValueByKey(CORE.Helpers.ConstantHelpers.Configuration.Tutoring.QUANTITY_TUTORING_SESSION));


            var model = new TUTORING.ViewModels.TemplatesViewModels.ExportPdfTutorsViewModel()
            {
                CareerName = career.Name,
                TermName = term.Name,
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                QuantitySession = quantitySession,
                Result = tutorData
            };

            model.TotalTutoringStudents = model.Result.Sum(x => x.TutoringStudents);
            model.TotalDataTutoringStudents = model.Result.Sum(x => x.DataTutoringStudents);
            model.TotalSingleSessions = model.Result.Sum(x => x.SingleSessions);
            model.TotalReferred = model.Result.Sum(x => x.Referred);
            model.TotalAttended = model.Result.Sum(x => x.Attended);

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/StatsTutor.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\pages\pdf\statsreport.css");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Landscape,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                    UserStyleSheet = cssPath,
                    EnableJavascript = true
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene un reporte de los problemas en las sesiones de tutoría 
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="category">Indicador de la categoría del problema</param>
        /// <returns>Retorna un reporte en formato PDF</returns>
        [HttpGet("{termId}/pdf-problem-stats")]
        public async Task<IActionResult> ExportPdfProblemStats(Guid termId, byte? category = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            var result = await _tutoringProblemService.GetReportStatsProblemsPDF(termId, null, category);
            var model = new TUTORING.ViewModels.TemplatesViewModels.ExportPdfProblemViewModel()
            {
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),

                Result = result
            };

            model.TotalCount = model.Result.Sum(x => x.Count);

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/StatsProblem.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\pages\pdf\statsreport.css");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                    UserStyleSheet = cssPath,
                    EnableJavascript = true
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene un reporte de los problemas en las tutorias por escuela profesional
        /// </summary>
        /// <param name="id">Identificador de la escuela profesional</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="category">Indicador de la categoría del problema</param>
        /// <returns>Retorna un reporte en formato PDF</returns>
        [HttpGet("periodo/{termId}/escuela/{id}/pdf-problem-school-stats")]
        public async Task<IActionResult> ExportPdfProblemSchoolStats(Guid id, Guid termId, byte? category = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            var result = await _tutoringProblemService.GetReportStatsProblemsPDF(termId, id, category);

            var model = new TUTORING.ViewModels.TemplatesViewModels.ExportPdfProblemViewModel()
            {
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),

                Result = result
            };

            model.TotalCount = model.Result.Sum(x => x.Count);

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/StatsProblem.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\pages\pdf\statsreport.css");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                    UserStyleSheet = cssPath,
                    EnableJavascript = true
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtiene un reporte de los problemas en las tutorias por escuela profesional y tutor
        /// </summary>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="category">Indicador de la categoría del problema</param>
        /// <returns>Retorna un reporte en formato PDF</returns>
        [HttpGet("periodo/{termId}/escuela/{careerId}/tutor/{tutorId}/pdf-problem-tutor-stats")]
        public async Task<IActionResult> ExportPdfProblemTutorStats(Guid careerId, string tutorId, Guid termId, byte? category = null)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            var result = await _tutoringProblemService.GetReportStatsProblemsPDF(termId, careerId, category, tutorId);

            var model = new TUTORING.ViewModels.TemplatesViewModels.ExportPdfProblemViewModel()
            {
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                Result = result
            };

            model.TotalCount = model.Result.Sum(x => x.Count);

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/StatsProblem.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\pages\pdf\statsreport.css");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                    UserStyleSheet = cssPath,
                    EnableJavascript = true
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }

        /// <summary>
        /// Obtieen un reporte de las sesiones de tutoría asignadas a un tutor
        /// </summary>
        /// <param name="careerId">Identificador de escuela profesional</param>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un reporte en formato PDF</returns>
        [HttpGet("periodo/{termId}/escuela/{careerId}/tutor/{tutorId}/pdf-student-tutor-stats")]
        public async Task<IActionResult> ExportPdfStudentTutorStats(Guid careerId, string tutorId, Guid termId)
        {
            if (termId == Guid.Empty)
            {
                termId = (await GetActiveTermId()).Value;
            }
            var normalizedDate = DateTime.UtcNow.ToDefaultTimeZone();

            var career = await _careerService.Get(careerId);
            var term = await _termService.Get(termId);

            var result = await _tutoringStudentService.GetReportStatsForTutorPDF(termId, careerId, tutorId);

            var model = new TUTORING.ViewModels.TemplatesViewModels.ExportPdfStudentViewModel
            {
                Career = career.Name,
                Day = $"{normalizedDate.Day}",
                Month = ConstantHelpers.MONTHS.VALUES[normalizedDate.Month].ToLower(),
                Year = $"{normalizedDate.Year}",
                Today = DateTime.UtcNow.ToDefaultTimeZone(),
                Logo = Path.Combine(_hostingEnvironment.WebRootPath, $@"images/themes/{CORE.Helpers.GeneralHelpers.GetTheme()}\logo-report.png"),
                JsPath = Path.Combine(_hostingEnvironment.WebRootPath, @"js\lib\jsbarcode\JsBarcode.all.min.js"),
                TermName = term.Name,
                Result = result
            };

            model.TotalMultipleSessions = model.Result.Sum(x => x.MultipleSessions);
            model.TotalSingleSessions = model.Result.Sum(x => x.SingleSessions);
            model.TotalReferred = model.Result.Sum(x => x.Referred);
            model.TotalAttended = model.Result.Sum(x => x.Attended);

            var viewToString = await _viewRenderService.RenderToStringAsync("/Views/Templates/StatsStudent.cshtml", model);
            var cssPath = Path.Combine(_hostingEnvironment.WebRootPath, @"css\pages\pdf\statsreport.css");

            var globalSettings = new DinkToPdf.GlobalSettings
            {
                ColorMode = DinkToPdf.ColorMode.Color,
                Orientation = DinkToPdf.Orientation.Portrait,
                PaperSize = DinkToPdf.PaperKind.A4,
                Margins = new DinkToPdf.MarginSettings { Top = 10, Bottom = 0, Left = 10, Right = 10 }
            };

            var objectSettings = new DinkToPdf.ObjectSettings
            {
                HtmlContent = viewToString,
                WebSettings =
                {
                    DefaultEncoding = "utf-8",
                    UserStyleSheet = cssPath,
                    EnableJavascript = true
                }
            };
            var pdf = new DinkToPdf.HtmlToPdfDocument()
            {
                GlobalSettings = globalSettings,
                Objects = { objectSettings }
            };
            var fileByte = _dinkConverter.Convert(pdf);
            //HttpContext.Response.Headers["Set-Cookie"] = "fileDownload=true; path=/";
            return File(fileByte, "application/pdf");
        }
    }
}
