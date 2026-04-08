using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Admin.ViewModels.ReferredTutoringStudentViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.TUTORING.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TUTORING_ADMIN + "," + ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN)]
    [Area("Admin")]
    [Route("admin/referidos")]
    public class ReferredTutoringStudentController : BaseController
    {
        private readonly ITutorService _tutorService;
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutoringSessionStudentService _tutoringSessionStudentService;
        private readonly ITutoringSessionProblemService _tutoringSessionProblemService;
        private readonly IHistoryReferredTutoringStudentService _historyReferredTutoringStudentService;

        public ReferredTutoringStudentController(
                ITutorService tutorService,
                ITutoringStudentService tutoringStudentService,
                ITutoringSessionStudentService tutoringSessionStudentService,
                ITutoringSessionProblemService tutoringSessionProblemService,
                IUserService userService,
                IDataTablesService dataTablesService,
                ITermService termService,
                IHistoryReferredTutoringStudentService historyReferredTutoringStudentService
            ) : base(termService, userService, dataTablesService)
        {
            _tutorService = tutorService;
            _tutoringStudentService = tutoringStudentService;
            _tutoringSessionProblemService = tutoringSessionProblemService;
            _tutoringSessionStudentService = tutoringSessionStudentService;
            _historyReferredTutoringStudentService = historyReferredTutoringStudentService;
        }

        /// <summary>
        /// Obtiene la vista inicial de referidos
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de los tutorados segun los filtros
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetTutorReferredStats(Guid termId, Guid? careerId = null, string tutorId = null, string search = null)
        {
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringSessionStudentService.GetTutoringSessionStudentsDatatable(sentParameters, search, null, careerId, termId, tutorId);
            var newData = result.Data.Select(x => new
            {
                id = x.Id,
                sessionId = x.TutoringSessionId,
                picture = x.TutoringStudent.Student.User.Picture,
                studentId = x.TutoringStudentStudentId,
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
                DrawCounter = result.DrawCounter,
                RecordsTotal = result.RecordsTotal,
                RecordsFiltered = result.RecordsFiltered
            };
            return Ok(newResult);
        }

        /// <summary>
        /// Obtiene el detalle de un tutorado
        /// </summary>
        /// <param name="tutoringSessionId">Identificador de la sesión de tutoria</param>
        /// <param name="tutoringStudentId">Identificador del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{tutoringSessionId}/{tutoringStudentId}/get")]
        public async Task<IActionResult> Get(Guid tutoringSessionId, Guid tutoringStudentId)
        {
            if (tutoringSessionId == Guid.Empty)
                return BadRequest($"No se pudo encontrar una sesión con el Id '{tutoringSessionId}'.");
            if (tutoringStudentId == Guid.Empty)
                return BadRequest($"No se pudo encontrar un estudiante con el Id '{tutoringStudentId}'.");
            var tutoringSessionStudent = await _tutoringSessionStudentService.GetByTutoringSessionIdAndTutoringStudentId(tutoringSessionId, tutoringStudentId);
            return Ok(new
            {
                id = tutoringSessionStudent.Id,
                observation = tutoringSessionStudent.Observation,
                tutoringStudentId = tutoringSessionStudent.TutoringStudentStudentId,
                tutoringStudent = tutoringSessionStudent.TutoringStudent.Student.User.FullName
            });
        }

        /// <summary>
        /// obtiene los problemas registrados en la sesión de tutoría según los filtros
        /// </summary>
        /// <param name="id">Identificador de la sesión de tutoría</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("{id}/problemas/get")]
        public async Task<IActionResult> GetProblems(Guid id)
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
        /// Obtiene el historial de las sesiones de tutoría del tutorado
        /// </summary>
        /// <param name="tutoringStudentId">Identificador del tutorado</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{tutoringStudentId}/historial/get")]
        public async Task<IActionResult> GetHistory(Guid tutoringStudentId)
        {
            var data = await _tutoringSessionStudentService.GetAllByTutoringStudentId(tutoringStudentId);
            var result = data.Select(x => new
            {
                session = $"{x.TutoringSession.StartTime.ToLocalDateFormat()} {x.TutoringSession.StartTime.ToLocalTimeFormat()} - {x.TutoringSession.EndTime.ToLocalTimeFormat()}",
                supportOffice = x.SupportOffice?.Name,
                tutor = x.TutoringSession.Tutor.User.FullName,
                problems = string.Join(", ", x.TutoringSession.TutoringSessionProblems.Select(tsp => $"{tsp.TutoringProblem.Description} ({ConstantHelpers.TUTORING.PROBLEM_CATEGORIES.VALUES[tsp.TutoringProblem.Category]})")),
                observation = x.Observation
            }).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el historial de tutorias referidas según los filtros
        /// </summary>
        /// <param name="tutoringSessionId">Identificador de la sesión de tutoría</param>
        /// <param name="tutoringId">Identificador del tutorado</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("{tutoringSessionId}/{tutoringId}/history/get")]
        public async Task<IActionResult> GetHistoryTutoringReferred(Guid tutoringSessionId, Guid tutoringId, Guid termId)
        {
            var user = await GetCurrentUserAsync();
            var tutor = await _tutorService.Get(user.Id);
            var sentParameters = GetDatatableSentParameters();
            var result = await _historyReferredTutoringStudentService.GetAllHistoryReferredTutoringStudentDatatable(sentParameters, termId, user.Id, tutoringSessionId, tutoringId);
            //var result2 = await _tutoringSessionStudentService.GetTutoringSessionStudentsDatatable(sentParameters, search, null, tutor.CareerId, termId, user.Id);
            var newData = result.Data.Select(x => new
            {
                id = x.Id,
                sectionId = x.TutoringSessionStudent.TutoringSessionId,
                nameAttend = $"{x.Rol} -- {x.NameAttend}",
                session = $"{x.TutoringSessionStudent.TutoringSession.StartTime.ToLocalDateFormat()} {x.TutoringSessionStudent.TutoringSession.StartTime.ToLocalTimeFormat()} - {x.TutoringSessionStudent.TutoringSession.EndTime.ToLocalTimeFormat()}",
                supportOffice = x.SupportOfficeName,
                datetime = x.SendTime?.ToLocalDateTimeFormat() ?? "---",
                observation = x.Observation,
                problems = x.Problems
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
        /// Obtiene el detalle del historico de tutoría referida por su identificador 
        /// </summary>
        /// <param name="id">Identificador del historico registrado en la tutoría referida</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("{id}/history/detail")]
        public async Task<IActionResult> HistoryTutoringReferredDetail(Guid id)
        {
            var historyReferredTutoringStudent = await _historyReferredTutoringStudentService.GetWithData(id);

            var model = new HistoryReferredTutoringStudentViewModel
            {
                NameAttend = $"{historyReferredTutoringStudent.Rol} -- {historyReferredTutoringStudent.NameAttend}",
                Session = $"{historyReferredTutoringStudent.TutoringSessionStudent.TutoringSession.StartTime.ToLocalDateFormat()} {historyReferredTutoringStudent.TutoringSessionStudent.TutoringSession.StartTime.ToLocalTimeFormat()} - {historyReferredTutoringStudent.TutoringSessionStudent.TutoringSession.EndTime.ToLocalTimeFormat()}",
                SupportOfficeName = historyReferredTutoringStudent.SupportOfficeName,
                SendTime = historyReferredTutoringStudent.SendTime,
                Observation = historyReferredTutoringStudent.Observation,
                Problems = historyReferredTutoringStudent.Problems
            };
            return View(model);
        }
    }
}
