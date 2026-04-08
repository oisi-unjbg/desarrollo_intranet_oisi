using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Tutoring.Models.TutoringStudentViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Tutoring.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.PSYCHOLOGY)]
    [Area("Tutoring")]
    [Route("tutoria/tutorados-referidos")]
    public class TutoringStudentController : BaseController
    {
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutoringSessionService _tutoringSessionService;
        private readonly ISupportOfficeUserService _supportOfficeUserService;
        private readonly ITutoringSessionProblemService _tutoringSessionProblemService;
        private readonly ITutoringSessionStudentService _tutoringSessionStudentService;
        private readonly IConfigurationService _configurationService;
        private readonly IHistoryReferredTutoringStudentService _historyReferredTutoringStudentService;
        private readonly ITutorService _tutorService;
        private readonly ISupportOfficeService _supportOfficeService;
        public TutoringStudentController(
         ITutoringStudentService tutoringStudentService,
         ITutoringSessionService tutoringSessionService,
         ISupportOfficeUserService supportOfficeUserService,
         ITutoringSessionProblemService tutoringSessionProblemService,
         ITutoringSessionStudentService tutoringSessionStudentService,
         IDataTablesService dataTablesService,
         IUserService userService,
         IConfigurationService configurationService,
         IHistoryReferredTutoringStudentService historyReferredTutoringStudentService,
         ITutorService tutorService,
         ISupportOfficeService supportOfficeService) : base(userService, dataTablesService)
        {
            _tutoringStudentService = tutoringStudentService;
            _tutoringSessionService = tutoringSessionService;
            _supportOfficeUserService = supportOfficeUserService;
            _tutoringSessionProblemService = tutoringSessionProblemService;
            _tutoringSessionStudentService = tutoringSessionStudentService;
            _configurationService = configurationService;
            _historyReferredTutoringStudentService = historyReferredTutoringStudentService;
            _tutorService = tutorService;
            _supportOfficeService = supportOfficeService;
        }

        /// <summary>
        /// Obtiene la vista inicial de tutorados referidos
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene el detalle del tutorado segun los filtros
        /// </summary>
        /// <param name="id">Identificador del estudiante</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/{termId}/detalle")]
        public async Task<IActionResult> Detail(Guid id, Guid termId)
        {
            if (id == Guid.Empty)
                return BadRequest($"Id {id} inválido.");
            var tutoringStudent = await _tutoringStudentService.GetWithData(id, termId);
            if (tutoringStudent == null)
                return BadRequest($"Tutorado con id '{id}' no encontrado.");
            var model = new TutoringStudentViewModel
            {
                Id = tutoringStudent.StudentId,
                Name = tutoringStudent.Student.User.Name,
                MaternalSurname = tutoringStudent.Student.User.MaternalSurname,
                PaternalSurname = tutoringStudent.Student.User.PaternalSurname,
                Dni = tutoringStudent.Student.User.Dni,
                Email = tutoringStudent.Student.User.Email,
                PhoneNumber = tutoringStudent.Student.User.PhoneNumber,
                PictureUrl = tutoringStudent.Student.User.Picture,
                Sex = tutoringStudent.Student.User.Sex,
                BirthDate = tutoringStudent.Student.User.BirthDate.ToLocalDateFormat(),
                Address = tutoringStudent.Student.User.Address,
                UserName = tutoringStudent.Student.User.UserName,
                CareerId = tutoringStudent.Student.CareerId
            };
            return Ok(model);
        }

        /// <summary>
        /// Obtiene una lista de las sesiones de tutoria de estudiantes por tutorados
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="careerId">Identificador de la Escuela Profesional</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid? termId, Guid? careerId = null, string search = null)
        {
            var configuration = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.Tutoring.PSYCHOLOGY_SUPPORT_OFFICE);
            var supportOffice = Guid.TryParse(configuration, out var supportofficeId);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _tutoringSessionStudentService.GetTutoringSessionStudentsDatatable(sentParameters, search, supportofficeId, careerId, termId, null, false);
            var newData = result.Data.Select(x => new
            {
                id = x.Id,
                sessionId = x.TutoringSessionId,
                picture = x.TutoringStudent.Student.User.Picture,
                currentAcademicYear = x.TutoringStudent.Student.CurrentAcademicYear,
                studentId = x.TutoringStudentStudentId,
                name = x.TutoringStudent.Student.User.FullName,
                dni = x.TutoringStudent.Student.User.Dni,
                phone = x.TutoringStudent.Student.User.PhoneNumber,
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
                DrawCounter = result.DrawCounter,
                RecordsTotal = result.RecordsTotal,
                RecordsFiltered = result.RecordsFiltered
            };
            return Ok(newResult);
        }

        /// <summary>
        /// Guarda la asistencia a la tutoria
        /// </summary>
        /// <param name="tutoringSessionId">Identificador de la session de tutoria</param>
        /// <param name="tutoringStudentId">Identificador del estudiante</param>
        /// <param name="model">Modelo que contiene la información de la tutoria y la asistencia</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{tutoringSessionId}/{tutoringStudentId}/atender/post")]
        public async Task<IActionResult> Attendance(Guid tutoringSessionId, Guid tutoringStudentId, TutoringSessionAttendanceViewModel model)
        {
            if (model.TutoringSessionId == Guid.Empty)
                return BadRequest($"No se pudo encontrar una sesión con el Id '{model.TutoringSessionId}'.");
            if (model.TutoringStudentId == Guid.Empty)
                return BadRequest($"No se pudo encontrar un estudiante con el Id '{model.TutoringStudentId}'.");
            var tutoringSessionStudent = await _tutoringSessionStudentService.GetByTutoringSessionIdAndTutoringStudentId(model.TutoringSessionId, model.TutoringStudentId);
            if (tutoringSessionStudent.Attended)
                return BadRequest($"No se puede modificar un tutorado ya atendido.");
            tutoringSessionStudent.Observation = model.Observation;
            tutoringSessionStudent.Attended = true;
            await _tutoringSessionStudentService.Update(tutoringSessionStudent);
            return Ok();
        }

        /// <summary>
        /// Obtiene los problemas durante la session de tutoria
        /// </summary>
        /// <param name="id">Identificador de la sesion de tutoria</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("{id}/problemas/get")]
        public async Task<IActionResult> GetProblems(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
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
        /// Crea un problema en la sesion de tutoria
        /// </summary>
        /// <param name="id">Identificador de la atención de tutoria</param>
        /// <param name="model">Modelo que contiene la informacion del problema de la atención de la tutoria</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{id}/problemas/crear/post")]
        public async Task<IActionResult> CreateProblem(Guid id, TutoringSessionProblemViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (model.TutoringSessionId == Guid.Empty)
                return BadRequest($"No se encontró una atención con Id '{model.TutoringSessionId}'.");
            if (await _tutoringSessionProblemService.AnyByTutoringSessionIdAndProblemId(model.TutoringSessionId, model.TutoringProblemId))
                return BadRequest($"El problema ya se ha registrado para la sesión.");
            var tutoringSessionProblem = new TutoringSessionProblem
            {
                TutoringSessionId = model.TutoringSessionId,
                TutoringProblemId = model.TutoringProblemId
            };
            await _tutoringSessionProblemService.Insert(tutoringSessionProblem);
            return Ok();
        }

        /// <summary>
        /// Elimina un problema en la atención de tutoria
        /// </summary>
        /// <param name="id">Identificador del problema de atencion de la tutoria</param>
        /// <param name="problemId">Identificador del problema de atencion de la tutoria</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{id}/problemas/eliminar/post")]
        public async Task<IActionResult> DeleteProblem(Guid id, Guid problemId)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (problemId == Guid.Empty)
                return BadRequest($"No se encontró una problema de tutoría con Id '{problemId}'.");
            await _tutoringSessionProblemService.DeleteById(problemId);
            return Ok();
        }

        /// <summary>
        /// Obtiene la session de tutoria del estudiante
        /// </summary>
        /// <param name="tutoringSessionId">Identificador de la sesion</param>
        /// <param name="tutoringStudentId">Identificador del estudiante</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{tutoringSessionId}/{tutoringStudentId}/referido/get")]
        public async Task<IActionResult> Get(Guid tutoringSessionId, Guid tutoringStudentId)
        {
            if (tutoringSessionId == Guid.Empty)
                return BadRequest($"No se pudo encontrar una sesión con el Id '{tutoringSessionId}'.");
            if (tutoringStudentId == Guid.Empty)
                return BadRequest($"No se pudo encontrar un estudiante con el Id '{tutoringStudentId}'.");
            var tutoringSessionStudent = await _tutoringSessionStudentService.GetByTutoringSessionIdAndTutoringStudentId(tutoringSessionId, tutoringStudentId);
            if (tutoringSessionStudent == null)
                return BadRequest($"No se pudo encontrar la sesión de estudiante por tutoría.");

            return Ok(new
            {
                supportOfficeId = tutoringSessionStudent.SupportOfficeId
            });
        }

        /// <summary>
        /// Guarda un registro de una tutoria referida
        /// </summary>
        /// <param name="tutoringSessionId">Identificador de la sesion</param>
        /// <param name="tutoringStudentId">Identificador del estudiante</param>
        /// <param name="supportOfficeId">Identificador de la oficina de apoyo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("{tutoringSessionId}/{tutoringStudentId}/referido/post")]
        public async Task<IActionResult> Set(Guid tutoringSessionId, Guid tutoringStudentId, Guid supportOfficeId)
        {
            if (tutoringSessionId == Guid.Empty)
                return BadRequest($"No se pudo encontrar una sesión con el Id '{tutoringSessionId}'.");
            var tutoringSession = await _tutoringSessionService.GetAllWithData(tutoringSessionId);
            if (tutoringStudentId == Guid.Empty)
                return BadRequest($"No se pudo encontrar un estudiante con el Id '{tutoringStudentId}'.");
            var tutoringSessionStudent = await _tutoringSessionStudentService.GetByTutoringSessionIdAndTutoringStudentId(tutoringSessionId, tutoringStudentId);
            if (tutoringSessionStudent == null)
                return BadRequest($"No se pudo encontrar la sesión de estudiante por tutoría.");
            var user = await GetCurrentUserAsync();
            var supportOfficeName = await _supportOfficeService.Get(supportOfficeId);
            var supporOfficeAttend = await _supportOfficeUserService.GetByUser(user.Id);
            tutoringSessionStudent.SupportOfficeId = supportOfficeId;
            tutoringSessionStudent.Attended = false;
            tutoringSessionStudent.SendTime = DateTime.UtcNow;

            await _tutoringSessionStudentService.Update(tutoringSessionStudent);

            var history = new HistoryReferredTutoringStudent()
            {
                TutoringSessionStudentId = tutoringSessionStudent.Id,
                NameAttend = !string.IsNullOrEmpty(user.FullName) ? user.FullName : "--",
                Rol = !string.IsNullOrEmpty(supporOfficeAttend.SupportOffice.Name) ? supporOfficeAttend.SupportOffice.Name : " ",

                SendTime = DateTime.UtcNow,
                SupportOfficeName = !string.IsNullOrEmpty(supportOfficeName.Name) ? supportOfficeName.Name : " ",
                Observation = !string.IsNullOrEmpty(tutoringSessionStudent.Observation) ? tutoringSessionStudent.Observation : " ",
                Problems = string.Join(", ", tutoringSession.TutoringSessionProblems.Select(tsp => $"{tsp.TutoringProblem.Description} ({ConstantHelpers.TUTORING.PROBLEM_CATEGORIES.VALUES[tsp.TutoringProblem.Category]})")),
            };

            await _historyReferredTutoringStudentService.InsertHistoryReferredTutoringStudent(history);
            return Ok();
        }

        /// <summary>
        /// Obtiene una lista de las tutorias referidas segun los filtros
        /// </summary>
        /// <param name="tutoringSessionId">Identificador de la sesion de tutoria</param>
        /// <param name="tutoringId">Identificador de la tutoria</param>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("{tutoringSessionId}/{tutoringId}/history/get")]
        public async Task<IActionResult> GetHistoryTutoringReferred(Guid tutoringSessionId, Guid tutoringId, Guid termId)
        {
            var user = await GetCurrentUserAsync();
            var sentParameters = _dataTablesService.GetSentParameters();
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
        /// Obtiene el detalle del historia de la tutoria referida
        /// </summary>
        /// <param name="id">Identificador de la turoria referida</param>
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
