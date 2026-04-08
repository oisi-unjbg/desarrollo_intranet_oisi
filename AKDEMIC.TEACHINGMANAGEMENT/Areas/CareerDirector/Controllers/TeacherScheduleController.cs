using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.CareerDirector.Controllers
{
    [Authorize(Roles =  ConstantHelpers.ROLES.TEACHERS + "," + 
        ConstantHelpers.ROLES.CAREER_DIRECTOR+ "," + 
        ConstantHelpers.ROLES.DEAN + "," +
        ConstantHelpers.ROLES.DEAN_SECRETARY + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR + "," + 
        ConstantHelpers.ROLES.ACADEMIC_COORDINATOR + "," + 
        ConstantHelpers.ROLES.ACADEMIC_SECRETARY + "," + 
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_SECRETARY)]
    [Area("CareerDirector")]
    [Route("coordinador-academico/horarios")]
    public class TeacherScheduleController : BaseController
    {
        private readonly IClassService _classService;

        public TeacherScheduleController(UserManager<ApplicationUser> userManager, ITermService termService, IClassService classService) : base(userManager, termService)
        {
            _classService = classService;
        }

        /// <summary>
        /// Vista principal para ver los horarios asignados a los docentes en el periodo actual
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
            => View();

        /// <summary>
        /// Obtiene las clases asignadas al periodo actual en base a los siguientes parámetros
        /// </summary>
        /// <param name="id">Identificador del docente</param>
        /// <param name="start">Fec. Inicio</param>
        /// <param name="end">Fec. Fin</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetClasses(string id, DateTime start, DateTime end)
        {
            var dateStart = start.ToUniversalTime();
            var dateEnd = end.ToUniversalTime();

            var term = await GetActiveTerm();
            if (term == null)
                return BadRequest();

            id = id ?? _userManager.GetUserId(User);

            return Ok(await _classService.GetAllByTermIdTeacherIdAndDateRange(term.Id, id, dateStart, dateEnd));
        }

        /// <summary>
        /// Obtiene las clases del docente logueado en base a los siguientes parámetros
        /// </summary>
        /// <param name="start">Fec. Inicio</param>
        /// <param name="end">Fec. Fin</param>
        /// <returns>Retorna un Ok</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetClasses(DateTime start, DateTime end)
        {
            var dateStart = start.ToUniversalTime();
            var dateEnd = end.ToUniversalTime();

            var term = await GetActiveTerm();
            if (term == null)
                return BadRequest();

            var id = _userManager.GetUserId(User);

            return Ok(await _classService.GetAllByTermIdTeacherIdAndDateRange(term.Id, id, dateStart, dateEnd));
        }

        /// <summary>
        /// Obtiene las clases de un horario en base a los siguientes parámeotros
        /// </summary>
        /// <param name="id">Identificador del docente</param>
        /// <param name="cid">Identificador del horario</param>
        /// <returns></returns>
        [HttpGet("{id}/{cid}/get")]
        public async Task<IActionResult> GetClass(string id, Guid cid)
        {
            if (string.IsNullOrEmpty(id))
            {
                var user = await GetCurrentUserAsync();
                id = user.Id;
            }

            return Ok(await _classService.GetAsModelAByIdAndTeacherId(cid, id));
        }
    }
}
