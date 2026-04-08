using AKDEMIC.ENROLLMENT.Areas.Student.Models.EnrollmentSurvey;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Student.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.STUDENTS)]
    [Area("Student")]
    [Route("encuesta")]
    public class EnrollmentSurveyController : BaseController
    {
        private readonly IEnrollmentSurveyStudentService _enrollmentSurveyStudentService;
        private readonly IUserService _userService;
        private readonly ITermService _termService;
        private readonly IStudentService _studentService;
        private readonly IEnrollmentTurnService _enrollmentTurnService;

        public EnrollmentSurveyController(
            IEnrollmentSurveyStudentService enrollmentSurveyStudentService,
            IUserService userService,
            ITermService termService,
            IStudentService studentService,
            IEnrollmentTurnService enrollmentTurnService
            )
        {
            _enrollmentSurveyStudentService = enrollmentSurveyStudentService;
            _userService = userService;
            _termService = termService;
            _studentService = studentService;
            _enrollmentTurnService = enrollmentTurnService;
        }
        /// <summary>
        /// Vista inicial de la encuesta de estudiante a ser llenada previa a su matrícula
        /// </summary>
        /// <returns>Vista de encuesta del estudiante</returns>
        public async Task<IActionResult> Index()
        {
            var user = await _userService.GetUserByClaim(User);
            var student = await _studentService.GetStudentByUser(user.Id);
            var term = await _termService.GetActiveTerm();

            if (term == null)
                return RedirectToAction("Index", "Enrollment");

            if (term != null && term.EnrollmentEndDate < DateTime.UtcNow && (DateTime.UtcNow < term.ComplementaryEnrollmentStartDate || term.ComplementaryEnrollmentEndDate < DateTime.UtcNow))
                return RedirectToAction("Index", "Enrollment");

            var turn = await _enrollmentTurnService.GetByStudentIdAndTerm(student.Id, term.Id);

            if (turn == null)
                return RedirectToAction("Index", "Enrollment");

            if (!await _enrollmentSurveyStudentService.HasSurveyCompleted(student.Id, term.Id))
                return View();

            return RedirectToAction("Index", "Enrollment");
        }
        /// <summary>
        /// Método para finalizar la encuesta y enviar los datos ingresados por el usuario
        /// </summary>
        /// <param name="model">Parámetros de la encuesta</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("enviar")]
        public async Task<IActionResult> SendSurvey(EnrollmentSurveyViewModel model)
        {
            var term = await _termService.GetActiveTerm();

            if (term == null)
                return BadRequest("No existe un periodo activo.");

            var user = await _userService.GetUserByClaim(User);

            if (user == null)
                return BadRequest("No se encontró al usuario.");

            var student = await _studentService.GetStudentByUser(user.Id);

            if (student == null)
                return BadRequest("No se encontró al estudiante.");

            if (await _enrollmentSurveyStudentService.HasSurveyCompleted(student.Id, term.Id))
                return BadRequest("La encuesta ya ha sido respondida con anterioridad.");

            var survey = new EnrollmentSurveyStudent
            {
                HasComputerOrLaptop = model.HasComputerOrLaptop,
                HasInternet = model.HasInternet,
                HasSmartphone = model.HasSmartphone,
                InternetConnectionType = model.InternetConnectionType,
                StudentId = student.Id,
                TermId = term.Id
            };

            await _enrollmentSurveyStudentService.Insert(survey);
            return Ok();
        }
    }
}
