using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Areas.Tutor.ViewModels.TutoringAssistanceViewModels;
using AKDEMIC.TUTORING.Controllers;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Areas.Tutor.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTOR)]
    [Area("Tutor")]
    [Route("tutor/asistencia")]
    public class TutoringAssistanceController : BaseController
    {
        private readonly ITutoringSessionService _tutoringSessionService;
        private readonly ITutoringSessionStudentService _tutoringSessionStudentService;

        public TutoringAssistanceController(ITutoringSessionService tutoringSessionService,
            ITutoringSessionStudentService tutoringSessionStudentService,
            IUserService userService) : base(userService)
        {
            _tutoringSessionService = tutoringSessionService;
            _tutoringSessionStudentService = tutoringSessionStudentService;
        }

        /// <summary>
        /// Obtiene la vista inicial de las asistencias del tutor logeado
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public async Task<IActionResult> Index()
        {
            var user = await GetCurrentUserAsync();
            var tutoringSession = await _tutoringSessionService.GetByTutorIdAndDate(user.Id, DateTime.UtcNow, true);
            if (tutoringSession == null)
            {
                var nextT = await _tutoringSessionService.GetNearestSessionByTutorId(user.Id, null, true);
                var msg = "No se encuentra en un horario de sesión de tutoría grupal activa para la toma de asistencia.";
                var subMsg = "";
                if (nextT != null)
                {
                    var diff = (nextT.StartTime - DateTime.UtcNow).TotalHours;
                    if (diff < 1)
                    {
                        diff = (nextT.StartTime - DateTime.UtcNow).TotalMinutes;
                        subMsg = $"{diff:0} {(diff > 1 ? "minutos" : "minuto")}";
                    }
                    else if (diff >= 1 && diff < 24)
                    {
                        var mod = diff % 1;
                        var diffM = mod * 60;
                        subMsg =
                            $"{diff:0} {(diff > 1 ? "horas" : "hora")} {(mod != 0.00 ? $"y {diffM:##} {(diffM > 1.00 ? "minutos" : "minuto")}" : "")}";
                    }
                    else if (diff >= 24)
                    {
                        diff = (nextT.StartTime - DateTime.UtcNow).Days;
                        subMsg = $"{diff:0} {(diff > 1 ? "días" : "día")}";
                    }

                    msg += $" Su siguiente tutoría grupal será en {subMsg}. Fecha: {nextT.StartTime.ToLocalDateTimeFormat()}.";
                }
                return View("NoCurrentSession", msg);
            }
            var model = new TutoringSessionViewModel
            {
                Id = tutoringSession.Id,
                Date = tutoringSession.StartTime.ToLocalDateFormat(),
                StartTime = tutoringSession.StartTime.ToLocalTimeFormat(),
                EndTime = tutoringSession.EndTime.ToLocalTimeFormat(),
                Classroom = $"{tutoringSession.Classroom.Description} ({tutoringSession.Classroom.ClassroomType.Name})",
                Building = tutoringSession.Classroom.Building.Name,
                Campus = tutoringSession.Classroom.Building.Campus.Name
            };
            return View(model);
        }

        /// <summary>
        /// obtiene la lista de los alumnos que asistieron a las tutorias del tutor logeado
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("alumnos/get")]
        public async Task<IActionResult> GetTutoringStudents()
        {
            var user = await GetCurrentUserAsync();
            var tutoringSession = await _tutoringSessionService.GetByTutorIdAndDate(user.Id, DateTime.UtcNow, true);
            if (tutoringSession == null)
                return BadRequest($"No se encuentra en un horario de tutoría activo.");
            var tutoringSessionStudents = await _tutoringSessionStudentService.GetAllByTutoringSessionId(tutoringSession.Id);
            var result = tutoringSessionStudents.Select(x => new
            {
                x.TutoringSessionId,
                x.TutoringStudentStudentId,
                x.Absent,
                x.Grade,
                tutoringStudent = new AKDEMIC.ENTITIES.Models.Tutoring.TutoringStudent
                {
                    Student = new ENTITIES.Models.Generals.Student
                    {
                        User = new ENTITIES.Models.Generals.ApplicationUser
                        {
                            UserName = x.TutoringStudent.Student.User.UserName,
                            Name = x.TutoringStudent.Student.User.Name,
                            PaternalSurname = x.TutoringStudent.Student.User.PaternalSurname,
                            MaternalSurname = x.TutoringStudent.Student.User.MaternalSurname
                        }
                    }
                }
            });
            return Ok(result);
        }

        /// <summary>
        /// Registra la asistencia a la sesión de tutoría
        /// </summary>
        /// <param name="model">Lista de los asistentes a la sesión de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("registrar/post")]
        public async Task<IActionResult> RegisterAssistance(IEnumerable<TutoringAssistanceViewModel> model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var user = await GetCurrentUserAsync();
            var tutoringSession = await _tutoringSessionService.GetByTutorIdAndDate(user.Id, DateTime.UtcNow, true);
            if (tutoringSession == null)
                return BadRequest($"No se encuentra en un horario de tutoría activo.");
            foreach (var item in model)
            {
                var tutoringSessionStudent = await _tutoringSessionStudentService
                    .GetByTutoringSessionIdAndTutoringStudentId(tutoringSession.Id, item.TutoringStudentStudentId);
                if (tutoringSessionStudent == null)
                    return BadRequest($"No se encontró al estudiante con Id '{item.TutoringStudentStudentId}' en la Sesión con Id '{tutoringSession.Id}'.");
                tutoringSessionStudent.Absent = item.IsAbsent;
                tutoringSessionStudent.Grade = item.Grade;
                await _tutoringSessionStudentService.Update(tutoringSessionStudent);
            }
            tutoringSession.IsDictated = true;
            await _tutoringSessionService.Update(tutoringSession);
            return Ok();
        }
    }
}
