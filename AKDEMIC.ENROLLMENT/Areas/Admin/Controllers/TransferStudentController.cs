using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.CAREER_DIRECTOR + "," + CORE.Helpers.ConstantHelpers.ROLES.ACADEMIC_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/alumnos-traslado")]
    public class TransferStudentController : BaseController
    {
        private readonly IStudentService _studentService;
        public TransferStudentController( UserManager<ApplicationUser> userManager,
            IStudentService studentService,
            IDataTablesService dataTablesService) : base(userManager, dataTablesService)
        {
            _studentService = studentService;
        }
        /// <summary>
        /// Retorna la vista de la gestión de estudiantes con estado de traslado
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de estudiantes con estado de traslado según los filtros del usuario
        /// </summary>
        /// <param name="faculty">Id de la facultad</param>
        /// <param name="career">Id de la escuela</param>
        /// <returns>Objeto con la lista de estudiantes</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid faculty, Guid career)
        {
            var sentParamters = _dataTablesService.GetSentParameters();
            var userId = _userManager.GetUserId(User);
            var result = await _studentService.GetTransferStudentDataTable(sentParamters, User, userId, faculty, career);

            return Ok(result);
        }
        /// <summary>
        /// Método que finaliza el traslado del alumno y lo vuelve un estudiante regular de la escuela
        /// </summary>
        /// <param name="id">Id del estudiante</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("finalizar")]
        public async Task<IActionResult> Finalize(Guid id)
        {
            var student = await _studentService.Get(id);

            student.Status = CORE.Helpers.ConstantHelpers.Student.States.REGULAR;

            await _studentService.Update(student);

            return Ok();
        }
    }
}
