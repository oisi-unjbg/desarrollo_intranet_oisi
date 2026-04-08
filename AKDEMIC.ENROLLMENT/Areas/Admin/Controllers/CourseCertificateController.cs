using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.CourseCertificateViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENROLLMENT.Helpers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/certificados-cursos")]
    public class CourseCertificateController : BaseController
    {
        private readonly ICourseCertificateService _courseCertificateService;

        public CourseCertificateController(IDataTablesService dataTablesService, ICourseCertificateService courseCertificateService) : base(dataTablesService)
        {
            _courseCertificateService = courseCertificateService;
        }
        /// <summary>
        /// Vista inicial de la configuración de certificados de curso
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index() => View();
        /// <summary>
        /// Retorna la lista de certificados por curso
        /// </summary>
        /// <returns>Lista de certificados</returns>
        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _courseCertificateService.GetDatatable(sentParameters, null);
            return Ok(result);
        }
        /// <summary>
        /// Método para crear un nuevo certificado de curso
        /// </summary>
        /// <param name="model">Parámetros del certificado</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Create([Bind(Prefix = "Add")]CourseCertificateViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();

            var courseCertificate = new CourseCertificate
            {
                Name = model.Name,
                Description = model.Description
            };

            await _courseCertificateService.Insert(courseCertificate);
            return Ok();
        }
        /// <summary>
        /// Método para editar un certifiacdo
        /// </summary>
        /// <param name="model">Parámetros del certificado</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit([Bind(Prefix = "Edit")]CourseCertificateViewModel model)
        {
            if (!ModelState.IsValid || !model.Id.HasValue) return BadRequest();

            var courseCertificate = await _courseCertificateService.Get(model.Id.Value);

            courseCertificate.Name = model.Name;
            courseCertificate.Description = model.Description;

            await _courseCertificateService.Update(courseCertificate);

            return Ok();
        }
        /// <summary>
        /// Método para eliminar un certificado. En caso de tener información relacionada se retorna un mensaje de información relacionada.
        /// </summary>
        /// <param name="id">Id del certificado</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _courseCertificateService.DeleteById(id);
            }
            catch (Exception)
            {
                return BadRequest("El certificado posee información relacionada.");
            }

            return Ok();
        }
    }
}
