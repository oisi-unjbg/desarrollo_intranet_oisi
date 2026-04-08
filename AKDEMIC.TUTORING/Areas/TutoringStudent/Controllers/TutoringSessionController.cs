using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace AKDEMIC.TUTORING.Areas.TutoringStudent.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTORING_STUDENT)]
    [Area("TutoringStudent")]
    [Route("tutorado/sesiones")]
    public class TutoringSessionController : BaseController
    {
        private readonly ITutoringSessionService _tutoringSessionService;
        private readonly ITutoringSessionStudentService _tutoringSessionStudentService;
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutorService _tutorService;
        private readonly IStudentService _studentService;
        private readonly ITutoringSessionProblemService _tutoringSessionProblemService;
        private readonly ITutoringProblemFileService _tutoringProblemFileService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public TutoringSessionController(ITutoringSessionService tutoringSessionService,
            ITutoringSessionStudentService tutoringSessionStudentService,
            IStudentService studentService,
            ITutorService tutorService,
            ITutoringStudentService tutoringStudentService,
            ITutoringSessionProblemService tutoringSessionProblemService,
            IOptions<CloudStorageCredentials> storageCredentials,
            ITutoringProblemFileService tutoringProblemFileService,
            IConverter dinkConverter, IViewRenderService viewRenderService, IHostingEnvironment environment,
            IUserService userService,
            ITermService termService) : base(termService, userService)
        {
            _tutoringSessionService = tutoringSessionService;
            _tutoringSessionStudentService = tutoringSessionStudentService;
            _studentService = studentService;
            _tutoringStudentService = tutoringStudentService;
            _tutoringSessionProblemService = tutoringSessionProblemService;
            _tutoringProblemFileService = tutoringProblemFileService;
            _tutorService = tutorService;
            _storageCredentials = storageCredentials;
        }

        /// <summary>
        /// Obtiene la vista de las sesiones
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene una lista de las sesiones de tutoria para el estudiante logeado según los filtros
        /// </summary>
        /// <param name="start">Fecha de inicio</param>
        /// <param name="end">Fecha de fin</param>
        /// <param name="isMultiple">Indicador si fue multiple</param>
        /// <param name="isDictated">Indicador si fue dictada</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(DateTime start, DateTime end, bool? isMultiple = null, bool? isDictated = null)
        {
            var dateStart = start.ToUniversalTime();
            var dateEnd = end.ToUniversalTime();
            var user = await GetCurrentUserAsync();
            var tutoringStudent = await _tutoringStudentService.GetByUserId(user.Id);
            var data = await _tutoringSessionService.GetAllByDateRangeAndTutoringStudentId(dateStart, dateEnd, tutoringStudent.StudentId, isMultiple, isDictated);
            var result = data.Select(t => new
            {
                id = t.Id,
                title = $"Tutoría del {t.StartTime.ToDefaultTimeZone().ToString("dd/MM/yyyy")}",
                description = $"{t.Classroom.Description} ({t.Classroom.Building.Name} - {t.Classroom.Building.Campus.Name})",
                allDay = false,
                start = t.StartTime.ToDefaultTimeZone().ToString("yyyy-MM-dd HH:mm:ss"),
                end = t.EndTime.ToDefaultTimeZone().ToString("yyyy-MM-dd HH:mm:ss"),
                editable = false,
            }).ToList();
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el detalle de una sesión de tutoria para el usuario logeado
        /// </summary>
        /// <param name="id">Identificador de la sesión de tutoria</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> Get(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"Tutoría con Id '{id}' no encontrado.");
            var user = await GetCurrentUserAsync();
            var tutoringStudent = await _tutoringStudentService.GetByUserId(user.Id);
            var tutoringSession = await _tutoringSessionService.Get(id);
            var term = await GetActiveTerm();
            var result = new
            {
                id = tutoringSession.Id,
                classroomId = tutoringSession.ClassroomId,
                buildingId = tutoringSession.Classroom.BuildingId,
                campusId = tutoringSession.Classroom.Building.CampusId,
                date = tutoringSession.StartTime.ToLocalDateFormat(),
                start = tutoringSession.StartTime.ToLocalTimeFormat(),
                end = tutoringSession.EndTime.ToLocalTimeFormat(),
                absent = tutoringSession.TutoringSessionStudents.Where(s => s.TutoringStudentStudentId == tutoringStudent.StudentId).Select(s => s.Absent).FirstOrDefault(),
                grade = tutoringSession.TutoringSessionStudents.Where(s => s.TutoringStudentStudentId == tutoringStudent.StudentId).Select(s => s.Grade).FirstOrDefault(),
                editable = false,
                approved = tutoringSession.TutoringSessionStudents.Where(s => s.TutoringStudentStudentId == tutoringStudent.StudentId).Select(s => s.Grade).FirstOrDefault() >= (double)term.MinGrade,
                urlConference = tutoringSession.UrlConference,
                phoneTeacher = tutoringSession.Tutor.User.PhoneNumber
            };
            return Ok(result);
        }

        /// <summary>
        /// Obtiene los problemas de la sesión de tutoria
        /// </summary>
        /// <param name="sesionId">Identificador de la sesión de tutoria</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{sesionId}/problemas/get")]
        public async Task<IActionResult> GetProblems(Guid sesionId)
        {
            var result = await _tutoringSessionProblemService
                .GetAllByTutoringSessionId(sesionId);
            var data = result.Select(x => new
            {
                id = x.TutoringProblemId,
                code = x.TutoringProblem.Code,
                description = x.TutoringProblem.Description
            });
            return Ok(data);
        }

        /// <summary>
        /// Obtiene los archivos presentados en el problema de la sesión de tutoria
        /// </summary>
        /// <param name="problemId">Identificador del problema</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{sesionId}/problemas/{problemId}/archivos/get")]
        public async Task<IActionResult> GetFiles(Guid problemId)
        {
            var result = await _tutoringProblemFileService
                .GetAllByTutoringProblemId(problemId);
            var data = result.Select(x => new
            {
                x.Id,
                x.IsUrl,
                x.Name,
                x.Url
            });
            return Ok(data);
        }

        /// <summary>
        /// Descarga el archivo especificado del problema en la sesión
        /// </summary>
        /// <param name="id">Identificador del archivo</param>
        /// <returns>Retorna un archivo</returns>
        [HttpGet("archivos/{id}/descargar")]
        public async Task DownloadFile(Guid id)
        {
            var tutoringProblemFile = await _tutoringProblemFileService.Get(id);
            using (var mem = new MemoryStream())
            {
                var storage = new CloudStorageService(_storageCredentials);

                var storageName = tutoringProblemFile.Url.Split('/').Last();

                await storage.TryDownload(mem, CORE.Helpers.ConstantHelpers.CONTAINER_NAMES.TUTORING_PROBLEMS, storageName);

                // Download file
                var fileName = $"{tutoringProblemFile.Name}{Path.GetExtension(storageName)}";

                var text = $"inline;filename=\"{fileName}\"";

                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}
