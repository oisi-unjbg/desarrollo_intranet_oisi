using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.SectionCodeViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/codigos-de-seccion")]
    public class SectionCodeController : BaseController
    {
        private readonly ISectionCodeService _sectionCodeService;

        public SectionCodeController(
            ISectionCodeService sectionCodeService,
            IDataTablesService dataTablesService
        ) : base(dataTablesService)
        {
            _sectionCodeService = sectionCodeService;
        }
        /// <summary>
        /// Retorna la vista inicial de la gestión de códigos de sección
        /// </summary>
        /// <returns>Index del controlador</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Retorna la lista de códigos de sección existentes en el sistema
        /// </summary>
        /// <param name="searchValue">Término a filtrar</param>
        /// <returns>Objeto con la lista de códigos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAllSectionCodes(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _sectionCodeService.GetSectionCodeDatatable(sentParameters,  searchValue);
            return Ok(result);
        }
        /// <summary>
        /// Retorna la información de un código de sección
        /// </summary>
        /// <param name="id">Id del código</param>
        /// <returns>Objeto con inforamción del código</returns>
        [HttpGet("{id}/get")]
        public async Task<IActionResult> GetSectionCode(Guid id)
        {
            var sectionCode = await _sectionCodeService.Get(id);
            var result = new
            {
                id = sectionCode.Id,
                description = sectionCode.Description,
                order = sectionCode.Order
            };

            return Ok(result);
        }
        /// <summary>
        /// Método para insertar un nuevo código de sección
        /// </summary>
        /// <param name="viewModel">Parámetros del nuevo código de sección</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("add")]
        public async Task<IActionResult> AddSectionCode(SectionCodeViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest();

            var sectionCode = new SectionCode
            {
                Description = viewModel.Description,
                Order = viewModel.Order
            };

            await _sectionCodeService.Insert(sectionCode);
            return Ok();
        }
        /// <summary>
        /// Método para actualizar la información de un código de sección
        /// </summary>
        /// <param name="viewModel">Parámetros actualizados del código</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("edit")]
        public async Task<IActionResult> EditSectionCode(SectionCodeEditViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest();

            var sectionCode = await _sectionCodeService.Get(viewModel.Id);
            sectionCode.Description = viewModel.Description;
            sectionCode.Order = viewModel.Order;

            await _sectionCodeService.Update(sectionCode);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar un código de sección
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        [HttpPost("delete")]
        public async Task<IActionResult> DeleteSectionCode(Guid id)
        {
            var sectionCode = await _sectionCodeService.Get(id);
            await _sectionCodeService.Delete(sectionCode);
            return Ok();
        }
    }
}
