using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Admin.ViewModels.ReferredTutoringStudentViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Areas.Tutor.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTOR)]
    [Area("Tutor")]
    [Route("tutor/referidos")]
    public class ReferredTutoringStudentController : BaseController
    {
        private readonly ITutorService _tutorService;
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutoringSessionStudentService _tutoringSessionStudentService;
        private readonly ITutoringAttendanceService _tutoringAttendanceService;
        private readonly ITutoringAttendanceProblemService _tutoringAttendanceProblemService;
        private readonly ITutoringSessionProblemService _tutoringSessionProblemService;
        private readonly IHistoryReferredTutoringStudentService _historyReferredTutoringStudentService;

        public ReferredTutoringStudentController(
                ITutorService tutorService,
                ITutoringStudentService tutoringStudentService,
                IUserService userService,
                ITermService termService,
                ITutoringSessionStudentService tutoringSessionStudentService,
                IDataTablesService dataTablesService,
                ITutoringAttendanceService tutoringAttendanceService,
                ITutoringAttendanceProblemService tutoringAttendanceProblemService,
                ITutoringSessionProblemService tutoringSessionProblemService,
                IHistoryReferredTutoringStudentService historyReferredTutoringStudentService
            ) : base(termService, userService, dataTablesService)
        {
            _tutorService = tutorService;
            _tutoringStudentService = tutoringStudentService;
            _tutoringSessionStudentService = tutoringSessionStudentService;
            _tutoringAttendanceService = tutoringAttendanceService;
            _tutoringAttendanceProblemService = tutoringAttendanceProblemService;
            _tutoringSessionProblemService = tutoringSessionProblemService;
            _historyReferredTutoringStudentService = historyReferredTutoringStudentService;
        }

        /// <summary>
        /// Obtiene la vista inicial de los referidos
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una lista de los estudiantes referidos al tutor logeado
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="search">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetTutorReferredStats(Guid termId, string search = null)
        {
            var user = await GetCurrentUserAsync();
            var tutor = await _tutorService.Get(user.Id);
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringSessionStudentService.GetTutoringSessionStudentsDatatable(sentParameters, search, null, tutor.CareerId, termId, user.Id);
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
                DrawCounter = result.DrawCounter,
                RecordsTotal = result.RecordsTotal,
                RecordsFiltered = result.RecordsFiltered
            };
            return Ok(newResult);
        }

        /// <summary>
        /// Obtiene la lista de sesiones de tutorias según los filtros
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
        /// Obtiene los problemas en la sesión de tutoría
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
        /// Obtiene el historial de sesiones de tutoría referidas al usuario logeado según los filtros
        /// </summary>
        /// <param name="tutoringSessionId">Identificador de la sesión de tutoría</param>
        /// <param name="tutoringId">Identificador de la tutoría</param>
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
        /// Obtiene del detalle de tutoría referida
        /// </summary>
        /// <param name="id">Identificador de la tutoría referida</param>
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
