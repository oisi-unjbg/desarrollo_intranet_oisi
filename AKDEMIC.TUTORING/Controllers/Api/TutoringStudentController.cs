using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Helpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Controllers.Api
{
    [Route("api/tutorados")]
    [Authorize]
    public class TutoringStudentController : Controller
    {
        private readonly ITutoringStudentService _tutoringStudentService;
        private readonly ITutorService _tutorService;
        private readonly ITutoringCoordinatorService _tutoringCoordinatorService;
        private readonly ITutorTutoringStudentService _tutorTutoringStudentService;
        private readonly IUserService _userService;
        private readonly ITermService _termService;
        private readonly ISelect2Service _select2Service;
        public TutoringStudentController(
            ITutoringStudentService tutoringStudentService,
            ITutorService tutorService,
            ITutoringCoordinatorService tutoringCoordinatorService,
            ITutorTutoringStudentService tutorTutoringStudentService,
            IUserService userService,
            ITermService termService,
            ISelect2Service select2Service)
        {
            _tutoringStudentService = tutoringStudentService;
            _tutoringCoordinatorService = tutoringCoordinatorService;
            _tutorTutoringStudentService = tutorTutoringStudentService;
            _tutorService = tutorService;
            _userService = userService;
            _termService = termService;
            _select2Service = select2Service;
        }

        /// <summary>
        /// Busca los estudiantes en tutorados según los filtros
        /// </summary>
        /// <param name="careerId">Identificador de la escuela profesional</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("busqueda/get")]
        public async Task<IActionResult> GetAll(string term, Guid? careerId = null)
        {
            var activeTerm = await _termService.GetActiveTerm();
            if (activeTerm == null)
                return BadRequest("No existe un periodo activo");

            var result = await _tutoringStudentService.GetAllSearchStudent(term, activeTerm.Id, careerId);

            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los tutores por tutorado
        /// </summary>
        /// <param name="studentId">Identificador del estudiante</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("{studentId}/tutores/get")]
        public async Task<IActionResult> GetByTutoringStudentId(Guid studentId)
        {
            var activeTerm = await _termService.GetActiveTerm();
            if (activeTerm == null)
                return BadRequest("No existe un periodo activo");

            var result = await _tutorTutoringStudentService.GetTutorsByTutoringStudent(studentId, activeTerm.Id);
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los tutorados no asignados por tutor
        /// </summary>
        /// <param name="tutorId">Identificador del tutor</param>
        /// <param name="q">Texto de busqueda</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("no-asignados/{tutorId}/get")]
        [Authorize(Roles = ConstantHelpers.ROLES.TUTORING_COORDINATOR + "," + ConstantHelpers.ROLES.TUTORING_ADMIN + "," + ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN)]
        public async Task<IActionResult> GetNewTutoringStudents(string tutorId, string q)
        {
            var term = await _termService.GetActiveTerm();
            var user = await _userService.GetByUserName(HttpContext.User.Identity.Name);
            var tutoringCoordinator = await _tutoringCoordinatorService.Get(user.Id);
            Guid? careerId = null;
            if (tutoringCoordinator != null)
                careerId = tutoringCoordinator.CareerId;
            var data = await _tutoringStudentService.GetNewTutoringStudentsForTutor(tutorId, q, careerId);
            var status = data.Select(x => new {
                disapproved = x.Student.StudentSections.Any(y => y.Section.CourseTerm.TermId == term.Id && y.Try == 2),
                risk = x.Student.StudentSections.Any(y => y.Section.CourseTerm.TermId == term.Id && y.Try > 2),
            });
            var result = data.Select(x => new
            {
                id = x.StudentId,
                text = $"{x.Student.User.FullName} - " +
                $"{(x.Student.StudentSections.Any(y => y.Section.CourseTerm.TermId == term.Id && y.Try == 2) ? "DESAPROBADO" : ((x.Student.StudentSections.Any(y => y.Section.CourseTerm.TermId == term.Id && y.Try > 2) ? "RIESGO ACADÉMICO" : "REGULAR")))}"
            }).ToList();
            return Ok(new { items = result });
        }

        /// <summary>
        /// Obtiene los tutorados no asignados por usuario logeado
        /// </summary>
        /// <param name="term">Identificador del periodo académico</param>
        /// <param name="q">Texto de busqueda</param>
        /// <param name="academicYear">Ciclo académico</param>
        /// <param name="condition">Indicador de la condición</param>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("no-asignados/getall")]
        [Authorize(Roles = ConstantHelpers.ROLES.TUTORING_COORDINATOR + "," + ConstantHelpers.ROLES.TUTORING_ADMIN + "," + ConstantHelpers.ROLES.TUTORING_COORDINADOR_ADMIN + "," + ConstantHelpers.ROLES.SUPERADMIN)]
        public async Task<IActionResult> GetNewTutoringStudentsAll(Guid term, string q, int academicYear = -99, int condition = 0)
         {
            var user = await _userService.GetByUserName(HttpContext.User.Identity.Name);
            var tutoringCoordinator = await _tutoringCoordinatorService.Get(user.Id);
            Guid? careerCoordinator;
            if (tutoringCoordinator != null)
                careerCoordinator = tutoringCoordinator.CareerId;
            else
                careerCoordinator = null;
            var parameter = _select2Service.GetRequestParameters();

            int? academicYearFilter = null;
            int? conditionFilter = null;

            if (academicYear != -99) academicYearFilter = academicYear;
            if (condition != 0) conditionFilter = condition;

            var result = await _tutoringStudentService.GetNewTutoringStudentsAllForTutor(parameter, term, q, careerCoordinator, academicYearFilter, conditionFilter);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene los tutorados del usuario logeado
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("propios/get")]
        [Authorize(Roles = ConstantHelpers.ROLES.TUTOR)]
        public async Task<IActionResult> GetNewTutoringStudents()
        {
            var user = await _userService.GetByUserName(HttpContext.User.Identity.Name);
            var term = await _termService.GetActiveTerm();
            var data = await _tutoringStudentService.GetAllAssignedToTutor(user.Id, null, term.Id);
            var result = data.Select(x => new
            {
                id = x.StudentId,
                text = x.Student.User.FullName
            }).ToList();
            return Ok(new { items = result });
        }
    }
}
