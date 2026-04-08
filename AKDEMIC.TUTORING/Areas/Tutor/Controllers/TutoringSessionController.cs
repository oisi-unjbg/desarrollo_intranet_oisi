using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Tutoring;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Implementations;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringSessionViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using AKDEMIC.TUTORING.Services.Email;
using Bogus.DataSets;
using iTextSharp.text.pdf.qrcode;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Areas.Tutor.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTOR)]
    [Area("Tutor")]
    [Route("tutor/sesiones")]
    public class TutoringSessionController : BaseController
    {
        private readonly ITutoringSessionService _tutoringSessionService;
        private readonly IStudentService _studentService;
        private readonly ITutoringSessionStudentService _tutoringSessionStudentService;
        private readonly ITutoringSessionProblemService _tutoringSessionProblemService;
        private readonly ITutoringProblemFileService _tutoringProblemFileService;
        private readonly IClassService _classService;
        private readonly IEmailSender _emailSender;
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutorService _tutorService;
        private readonly IClassroomService _classroomService;
        private readonly IConfigurationService _configurationService;
        public TutoringSessionController(ITutoringSessionService tutoringSessionService,
            ITutoringSessionStudentService tutoringSessionStudentService,
            ITutoringSessionProblemService tutoringSessionProblemService,
            IStudentService studentService,
            ITutoringProblemFileService tutoringProblemFileService,
            IClassService classService,
            IUserService userService,
            IEmailSender emailSender,
            ITermService termService,
            ITutoringStudentService tutoringStudentService,
            IClassroomService classroomService,
            ITutorService tutorService,
            IConfigurationService configurationService) : base(termService, userService)
        {
            _tutoringSessionService = tutoringSessionService;
            _tutoringSessionStudentService = tutoringSessionStudentService;
            _classService = classService;
            _tutoringSessionProblemService = tutoringSessionProblemService;
            _tutoringProblemFileService = tutoringProblemFileService;
            _emailSender = emailSender;
            _tutoringStudentService = tutoringStudentService;
            _tutorService = tutorService;
            _classroomService = classroomService;
            _studentService = studentService;
            _configurationService = configurationService;
        }

        /// <summary>
        /// Obtiene la vista inicial de la sesión de tutoría
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene las sesiones de tutoría del usuario logeado según los filtros
        /// </summary>
        /// <param name="start">Fecha de inicio</param>
        /// <param name="end">Fecha de fin</param>
        /// <param name="isMultiple">Indicador de si fueron multiples alumnos</param>
        /// <param name="isDictated">Indicador de si fue dictada</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(DateTime start, DateTime end, bool? isMultiple = null, bool? isDictated = null)
        {
            var dateStart = start.ToUniversalTime();
            var dateEnd = end.ToUniversalTime();
            var user = await GetCurrentUserAsync();
            var data = await _tutoringSessionService.GetAllByDateRangeAndTutorId(dateStart, dateEnd, user.Id, isMultiple, isDictated);
            var result = data.Select(t => new
            {
                id = t.Id,
                title = $"Tutoría del {t.StartTime.ToDefaultTimeZone().ToString("dd/MM/yyyy")}",
                description = $"{t.Classroom.Description} ({t.Classroom.Building.Name} - {t.Classroom.Building.Campus.Name})",
                allDay = false,
                start = t.StartTime.ToDefaultTimeZone().ToString("yyyy-MM-dd HH:mm:ss"),
                end = t.EndTime.ToDefaultTimeZone().ToString("yyyy-MM-dd HH:mm:ss"),
                editable = t.StartTime > DateTime.UtcNow,
                editableLink = t.StartTime < DateTime.UtcNow && t.EndTime > DateTime.UtcNow
            }).ToList();
            return Ok(result);
        }

        /// <summary>
        /// obtiene el detalle de la sesión de tutoría
        /// </summary>
        /// <param name="id">Identificador de la sesión de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> Get(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"Tutoría con Id '{id}' no encontrado.");
            var tutoringSession = await _tutoringSessionService.Get(id);
            var result = new
            {
                id = tutoringSession.Id,
                classroomId = tutoringSession.ClassroomId,
                buildingId = tutoringSession.Classroom.BuildingId,
                campusId = tutoringSession.Classroom.Building.CampusId,
                topic = tutoringSession.Topic,
                date = tutoringSession.StartTime.ToLocalDateFormat(),
                start = tutoringSession.StartTime.ToLocalTimeFormat(),
                end = tutoringSession.EndTime.ToLocalTimeFormat(),
                students = tutoringSession.TutoringSessionStudents.Select(s => s.TutoringStudentStudentId).ToArray(),
                editable = tutoringSession.StartTime > DateTime.UtcNow,
                editableLink = tutoringSession.StartTime < DateTime.UtcNow && tutoringSession.EndTime > DateTime.UtcNow,
                urlConference = tutoringSession.UrlConference
            };
            return Ok(result);
        }

        /// <summary>
        /// Crea una nueva sesión de tutoría
        /// </summary>
        /// <param name="model">Modelo que contiene la información de la sesión de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("crear/post")]
        public async Task<IActionResult> Create([Bind(Prefix = "Add")] TutoringSessionViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var user = await GetCurrentUserAsync();
            var classroom = await _classroomService.Get(model.ClassroomId);
            if (classroom == null)
                return BadRequest("El aula no existe");
            var tutoringSession = new TutoringSession
            {
                TutorId = user.Id,
                ClassroomId = classroom.Id
            };

            return await SaveTutorialSession(model, tutoringSession, true);
        }

        /// <summary>
        /// Edita una sesión de tutoría
        /// </summary>
        /// <param name="model">Modelo que contiene la información de la sesión de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> Edit([Bind(Prefix = "Edit")] TutoringSessionViewModel model)
        {
            var tutoringSession = await _tutoringSessionService.Get(model.Id.Value);
            if (model.EditableLink.HasValue)
            {
                if (model.EditableLink.Value)
                {
                    tutoringSession.UrlConference = model.UrlConference;
                    await _tutoringSessionService.Update(tutoringSession);
                    return Ok();
                }

            }
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (!model.Id.HasValue)
                return BadRequest($"Tutoría con Id '{model.Id}' no encontrado.");
            if (tutoringSession == null)
                return BadRequest($"Tutoría con Id '{model.Id.Value}' no encontrado.");
            if (tutoringSession.IsDictated)
                return BadRequest("No se puede modificar una tutoría dictada.");
            if (tutoringSession.StartTime < DateTime.UtcNow)
                return BadRequest("No se puede modificar una tutoría pasada.");

            var classroom = await _classroomService.Get(model.ClassroomId);
            if (classroom == null)
                return BadRequest("El aula no existe");

            tutoringSession.ClassroomId = classroom.Id;
            return await SaveTutorialSession(model, tutoringSession, true);
        }


        /// <summary>
        /// Edita el tiempo de la sesión de tutoría
        /// </summary>
        /// <param name="id">Identificador de la sesión de tutoría</param>
        /// <param name="date">Fecha de la sesión</param>
        /// <param name="start">Fecha de inicio</param>
        /// <param name="end">Fecha de fin</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-tiempo/post")]
        public async Task<IActionResult> EditTime(Guid id, string date, string start, string end)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se pudo encontrar una sesión de tutoría con Id '{id}'.");
            if (string.IsNullOrEmpty(date) || string.IsNullOrEmpty(start) || string.IsNullOrEmpty(end))
                return BadRequest($"Datos de entrada inválidos.");
            var tutoringSession = await _tutoringSessionService.Get(id);
            if (tutoringSession == null)
                return BadRequest($"No se pudo encontrar la sesión de tutoría con Id '{id}'.");
            if (tutoringSession.StartTime < DateTime.UtcNow)
                return BadRequest("No se puede modificar una tutoría pasada.");
            var tutoringStudents = tutoringSession.TutoringSessionStudents.Select(x => x.TutoringStudentStudentId).ToList();
            var classroom = tutoringSession.ClassroomId;
            return await SaveTutorialSession(new TutoringSessionViewModel { Id = id, Date = date, Start = start, End = end, TutoringStudentIds = tutoringStudents, ClassroomId = classroom }, tutoringSession, false);
        }

        /// <summary>
        /// Metodo privado para guardar la sesión de tutoria
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros para guardar en la entidad de la sesión de tutoría</param>
        /// <param name="tutoringSession">Entidad de la sesión de tutoria</param>
        /// <param name="checkStudents">Indicador de verificación de estudiantes</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        private async Task<IActionResult> SaveTutorialSession(TutoringSessionViewModel model, TutoringSession tutoringSession, bool checkStudents)
        {
            tutoringSession.Topic = model.Topic;
            tutoringSession.StartTime = ConvertHelpers.DatetimepickerToUtcDateTime($"{model.Date} {model.Start}");
            tutoringSession.EndTime = ConvertHelpers.DatetimepickerToUtcDateTime($"{model.Date} {model.End}");
            tutoringSession.UrlConference = model.UrlConference;
            var currentTerm = await GetActiveTerm();
            if (currentTerm == null)
                return BadRequest("No existe un período activo");
            tutoringSession.TermId = currentTerm.Id;

            // Hard Validation
            var localStartTime = tutoringSession.StartTime.ToDefaultTimeZone();
            var localEndTime = tutoringSession.EndTime.ToDefaultTimeZone();
            var totalStartMins = localStartTime.Minute + localStartTime.Hour * 60;
            var totalEndMins = localEndTime.Minute + localEndTime.Hour * 60;
            if ((totalStartMins > 0 && totalStartMins < 420) || (totalEndMins > 0 && totalEndMins < 420))
                return BadRequest("Horas inválidas");

            if (tutoringSession.EndTime.ToDefaultTimeZone().Hour == 0)
                tutoringSession.EndTime = tutoringSession.EndTime.AddDays(1);
            if (tutoringSession.StartTime.ToDefaultTimeZone().Hour == 0)
                tutoringSession.StartTime = tutoringSession.StartTime.AddDays(1);

            if (tutoringSession.EndTime <= tutoringSession.StartTime)
                return BadRequest("La hora de fin debe ser mayor a la hora de inicio.");

            //quitar validacion comentar por prueba
            if (tutoringSession.StartTime < DateTime.UtcNow)
                return BadRequest("La fecha y hora programada es inválida.");

            #region Validacion de cruce de horario
            //var cruceconfi = config();
            Dictionary<string, string> values = await _configurationService.GetDataDictionary();
            var crossSchedule = bool.Parse(GetConfigurationValue(values, CORE.Helpers.ConstantHelpers.Configuration.Tutoring.PERMIT_CROSS_SCHEDULE));
            if (!crossSchedule)
            {
                var crossClass = await _classService.AnyCrossingByClassroomIdAndDateRange(tutoringSession.ClassroomId, tutoringSession.StartTime, tutoringSession.EndTime);
                var crossTutoringSession = await _tutoringSessionService.AnyCrossingByClassroomIdAndDateRange(tutoringSession.ClassroomId, tutoringSession.StartTime, tutoringSession.EndTime, tutoringSession.Id);

                //comentar por prueba
                if (crossClass || crossTutoringSession)
                    return BadRequest("El Aula seleccionada se encuentra ocupada en el rango de horas seleccionado.");

                var conflictedTutorClass = await _classService.GetByUserIdAndDateRange(tutoringSession.TutorId, tutoringSession.StartTime, tutoringSession.EndTime);
                var conflictedTutorial = await _tutoringSessionService.GetByTutorIdAndDateRange(tutoringSession.TutorId, tutoringSession.StartTime, tutoringSession.EndTime, tutoringSession.Id);

                //comentar por prueba
                if (conflictedTutorClass != null)
                    return BadRequest($"Ya cuenta con una clase programada que se cruza con el horario seleccionado. Sección {conflictedTutorClass.SectionCode} del curso {conflictedTutorClass.CourseCode} - {conflictedTutorClass.CourseName}.");
                if (conflictedTutorial != null)
                    return BadRequest($"Ya cuenta con una tutoría programada que se cruza con el horario seleccionado.");
            }

            #endregion




            foreach (var item in model.TutoringStudentIds)
            {
                var currentStudent = await _studentService.Get(item);
                var currentStudentUser = await _userService.Get(currentStudent.UserId);

                var conflictedTutoradoClass = await _classService.GetByUserIdAndDateRange(currentStudent.UserId, tutoringSession.StartTime, tutoringSession.EndTime);
                if (conflictedTutoradoClass != null)
                    return BadRequest($"El estudiante {currentStudentUser.UserName} - {currentStudentUser.FullName}, ya cuenta con una clase programada que se cruza con el horario seleccionado. Sección {conflictedTutoradoClass.SectionCode} del curso {conflictedTutoradoClass.CourseCode} - {conflictedTutoradoClass.CourseName}.");
            }

            if (model.Id.HasValue)
                await _tutoringSessionService.Update(tutoringSession);
            else
                await _tutoringSessionService.Insert(tutoringSession);

            if (checkStudents)
            {
                if (tutoringSession.TutoringSessionStudents != null && tutoringSession.TutoringSessionStudents.Any())
                {
                    var tutoringSessions = await _tutoringSessionStudentService.GetAllByTutoringSessionId(tutoringSession.Id);
                    await _tutoringSessionStudentService.DeleteRange(tutoringSessions);
                }

                await _tutoringSessionStudentService
                    .InsertRange(model.TutoringStudentIds.Select(x => new TutoringSessionStudent
                    {
                        TutoringSessionId = tutoringSession.Id,
                        TutoringStudentStudentId = x,
                        TutoringStudentTermId = currentTerm.Id,
                    }));
            }

            var classroom = await _classroomService.GetWithData(model.ClassroomId);

            foreach (var item in model.TutoringStudentIds)
            {
                var tutoringStudent = await _tutoringStudentService.GetWithData(item, currentTerm.Id);
                var user = await _userService.GetByUserName(HttpContext.User.Identity.Name);
                var tutor = await _tutorService.GetWithData(user.Id);

                var body = $"Se le ha asignado una sesion de tutoria. " +
                    $"Datos de la session: Sede: {classroom.Building.Campus.Name}, Pabellon: {classroom.Building.Name}, Aula: {classroom.Description} Fecha: {model.Date}, Hora Inicio: {model.Start}, Hora Fin: {model.End}, Telefono del Docente: {tutor.User.PhoneNumber}, Enlace de Conferencias: {model.UrlConference}";
                if (tutoringStudent.Student.User.Email != null)
                {
                    try
                    {
                        await _emailSender.SendEmailTutorToTutoringStudentAsync(tutoringStudent.Student.User.Email, tutoringStudent.Student.User.Name, user.FullName, "Session de tutoria", body);
                    }
                    catch (Exception) { }
                }
            }

            return Ok();
        }


        /// <summary>
        /// Elimina la sesión de tutoría
        /// </summary>
        /// <param name="id"></param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"Tutoría de Id '{id}' no enconrtrado.");
            var tutoringSession = await _tutoringSessionService.Get(id);
            if (tutoringSession.IsDictated)
                return BadRequest($"No se puede eliminar una tutoría dictada.");
            if (tutoringSession.StartTime < DateTime.UtcNow)
                return BadRequest($"No se puede eliminar una tutoría pasada.");
            await _tutoringSessionService.Delete(tutoringSession);
            return Ok();
        }

        private string GetConfigurationValue(Dictionary<string, string> list, string key)
        {
            return list.ContainsKey(key) ? list[key] :
                CORE.Helpers.ConstantHelpers.Configuration.Tutoring.DEFAULT_VALUES.ContainsKey(key) ?
                CORE.Helpers.ConstantHelpers.Configuration.Tutoring.DEFAULT_VALUES[key] :
                CORE.Helpers.ConstantHelpers.Configuration.General.DEFAULT_VALUES[key];
        }

    }
}
