using System;
using System.Threading.Tasks;
using AKDEMIC.ENROLLMENT.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.EnrollmentMessageViewModels;
using AKDEMIC.CORE.Extensions;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_SUPPORT)]
    [Area("Admin")]
    [Route("admin/consultas")]
    public class EnrollmentMessageController : BaseController
    {
        private readonly IEnrollmentMessageService _enrollmentMessageService;
        public EnrollmentMessageController(IEnrollmentMessageService enrollmentMessageService, IDataTablesService dataTablesService) : base(dataTablesService)
        {
            _enrollmentMessageService = enrollmentMessageService;
        }

        /// <summary>
        /// Retorna la vista inicial de consultas de matrícula
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();

        /// <summary>
        /// Retorna la lista de consultas enviadas por los estudiantes a través de la matrícula online
        /// </summary>
        /// <param name="careerId">Id de escuela</param>
        /// <param name="search">Término a filtrar</param>
        /// <returns>Lista de consultas</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid careerId, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _enrollmentMessageService.GetDataDatatable(sentParameters, careerId, search);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la información del mensaje seleccionado
        /// </summary>
        /// <param name="id">Id del mensaje de matrícula</param>
        /// <returns>Objeto con la información del mensaje</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetArea(Guid id)
        {
            var data = await _enrollmentMessageService.Get(id);

            var result = new
            {
                id = data.Id,
                username = string.IsNullOrEmpty(data.UserId) ? "---" : data.User.UserName,
                name = string.IsNullOrEmpty(data.UserId) ? data.Name : data.User.FullName,
                data.Email,
                data.Message,
                data.PhoneNumber,
                data.WasAttended,
                date = data.CreatedAt.ToLocalDateTimeFormat()
            };

            return Ok(result);
        }

        /// <summary>
        /// Método para actualizar el estado de la consulta y pasarla al estado de "Atendida"
        /// </summary>
        /// <param name="model">Parámetros del mensaje</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar/post")]
        public async Task<IActionResult> Edit(EnrollmentMessageViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var enrollment = await _enrollmentMessageService.Get(model.Id);

            enrollment.WasAttended = model.WasAttended;

            await _enrollmentMessageService.Update(enrollment);
            return Ok();
        }
    }
}
