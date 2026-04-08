using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Tutoring.Interfaces;
using AKDEMIC.TUTORING.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Areas.Tutor.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TUTOR)]
    [Area("Tutor")]
    [Route("tutor/atenciones")]
    public class TutoringAttendanceController : BaseController
    {
        private readonly ITutoringAttendanceService _tutoringAttendanceService;
        private readonly ITutoringAttendanceProblemService _tutoringAttendanceProblemService;
        private readonly ITutorService _tutorService;

        public TutoringAttendanceController(IUserService userService,
            ITutoringAttendanceService tutoringAttendanceService,
            ITutoringAttendanceProblemService tutoringAttendanceProblemService,
            IDataTablesService dataTablesService,
            ITutorService tutorService) : base(userService, dataTablesService)
        {
            _tutoringAttendanceService = tutoringAttendanceService;
            _tutorService = tutorService;
            _tutoringAttendanceProblemService = tutoringAttendanceProblemService;
        }

        /// <summary>
        /// Obtiene la vista inicial de las atenciones
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene los registros de las personas que asistieron a la tutoria, del usuario logeado
        /// </summary>
        /// <param name="termId">Identificador del periodo académico</param>
        /// <param name="search">texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll(Guid? termId = null, string search = null)
        {
            var sentParameters = GetDatatableSentParameters();
            var user = await GetCurrentUserAsync();
            var result = await _tutoringAttendanceService.GetTutoringAttendancesDatatable(sentParameters, search, null, user.Id, null, termId);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene el de detalle de las atenciones de la sesión de tutoría
        /// </summary>
        /// <param name="id">Identificador de la atencio de la sesión de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> Get(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"No se encontró una atención con el Id '{id}'");
            var tutoringAttendance = await _tutoringAttendanceService.GetWithData(id);
            if (tutoringAttendance == null)
                return BadRequest($"No se pudo encontrar una sesión con el Id '{id}'.");
            return Ok(new
            {
                id = tutoringAttendance.Id,
                observation = tutoringAttendance.Observation,
                tutoringStudentId = tutoringAttendance.TutoringStudentStudentId,
                tutoringStudent = tutoringAttendance.TutoringStudent.Student.User.FullName,
                tutorId = tutoringAttendance.TutorId,
                supportOfficeId = tutoringAttendance?.SupportOfficeId
            });
        }

        /// <summary>
        /// Obtiene los problemas ocurridos durante la atención de la tutoría
        /// </summary>
        /// <param name="id">Identificador de la atención de tutoría</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("{id}/problemas/get")]
        public async Task<IActionResult> GetProblems(Guid id)
        {
            var sentParameters = GetDatatableSentParameters();
            var result = await _tutoringAttendanceProblemService.GetTutoringAttendanceProblemsDatatable(sentParameters, null, id); 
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
    }
}
