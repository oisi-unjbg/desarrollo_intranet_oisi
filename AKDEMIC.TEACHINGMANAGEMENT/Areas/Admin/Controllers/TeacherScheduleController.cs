using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = 
        ConstantHelpers.ROLES.SUPERADMIN + "," +
        ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN + "," +
        ConstantHelpers.ROLES.TEACHERS + "," +
        ConstantHelpers.ROLES.ACADEMIC_ASSISTANT + "," +
        ConstantHelpers.ROLES.MANAGEMENT_SUPPORT + "," +
        ConstantHelpers.ROLES.ACADEMIC_DEPARTMENT_DIRECTOR
        )]
    [Area("Admin")]
    [Route("admin/horarios")]
    public class TeacherScheduleController : BaseController
    {
        private readonly IClassService _classService;
        private readonly ITeacherService _teacherService;
        private readonly INonTeachingLoadScheduleService _nonTeachingLoadScheduleService;

        public TeacherScheduleController(
            UserManager<ApplicationUser> userManager, 
            ITermService termService, 
            IClassService classService,
            ITeacherService teacherService,
            INonTeachingLoadScheduleService nonTeachingLoadScheduleService
            ) : base(userManager, termService)
        {
            _classService = classService;
            _teacherService = teacherService;
            _nonTeachingLoadScheduleService = nonTeachingLoadScheduleService;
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
            var term = await GetActiveTerm();
            if (term == null)
                return BadRequest("No hay periodo activo");

            id = id ?? _userManager.GetUserId(User);

            var result = await _teacherService.GetTeacherCompleteSchedule(term.Id, id, start.AddDays(-1), end.AddDays(1));
            return Ok(result);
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
            var term = await GetActiveTerm();
            if (term == null)
                return BadRequest("No hay periodo activo");

            var id = _userManager.GetUserId(User);

            var result = await _teacherService.GetTeacherCompleteSchedule(term.Id, id, start.AddDays(-1), end.AddDays(1));
            return Ok(result);

            //return Ok(await _classService.GetAllByTermIdTeacherIdAndDateRange(term.Id, id, dateStart, dateEnd));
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

            var @class = await _classService.GetAsModelAByIdAndTeacherId(cid, id);
            
            if(@class != null)
            {
                return Ok(@class);
            }
            else
            {
                var nonTeachingLoad = await _nonTeachingLoadScheduleService.GetScheduleObjectDetail(cid);
                return Ok(nonTeachingLoad);
            }

        }
    }
}
