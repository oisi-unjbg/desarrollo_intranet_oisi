using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.ScaleReportProfileViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/perfil-reporte-escalafonario")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + Helpers.ConstantHelpers.ROLES.REPORT_QUERIES)]
    public class ScaleReportProfileController : BaseController
    {
        private readonly IScaleReportProfileService _scaleReportProfileService;

        public ScaleReportProfileController(
            IScaleReportProfileService scaleReportProfileService,
            IDataTablesService dataTablesService
        ) :base(dataTablesService)
        {
            _scaleReportProfileService = scaleReportProfileService;
        }

        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene los perfiles de reporte escalafonario para mostrar la tabla
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Devuelve un objeto con los datos filtrados para mostrar en la tabla</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _scaleReportProfileService.GetReportProfileDataTable(sentParameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Agrega un nuevo perfil para el reporte escalafonario
        /// </summary>
        /// <param name="viewModel">Modelo del nuevo perfil para el reporte escalafonario</param>
        /// <returns>Devuelve un ok o badrequest</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(ScaleReportProfileViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimName = viewModel.Name.Trim();

            if (await _scaleReportProfileService.AnyByName(trimName)) return BadRequest("Ya existe un Perfil con este Nombre");

            var scaleReportProfile = new ScaleReportProfile
            {
                Name = trimName
            };

            await _scaleReportProfileService.Insert(scaleReportProfile);

            return Ok();
        }

        /// <summary>
        /// Obtiene un detalle de un perfil para el reporte escalafonario
        /// </summary>
        /// <param name="id">Identificador del perfil</param>
        /// <returns>Devuelve un ok o badrequest</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var scaleReportProfile = await _scaleReportProfileService.Get(id);
            if (scaleReportProfile == null) return BadRequest("No se encontró el perfil del reporte escalafonario");

            var result = new
            {
                scaleReportProfile.Id,
                scaleReportProfile.Name,
            };
            return Ok(result);
        }

        /// <summary>
        /// Actualiza el perfil de reporte escalafonario
        /// </summary>
        /// <param name="viewModel">Modelo del perfil de reporte para actualizar</param>
        /// <returns>Devuelve un ok o badrequest</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(ScaleReportProfileViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimName = viewModel.Name.Trim();

            if (await _scaleReportProfileService.AnyByName(trimName, viewModel.Id)) return BadRequest("Ya existe un Perfil con este Nombre");

            var scaleReportProfile = await _scaleReportProfileService.Get(viewModel.Id);

            scaleReportProfile.Name = trimName;

            await _scaleReportProfileService.Update(scaleReportProfile);

            return Ok();
        }

        /// <summary>
        /// Elimina un perfil de reporte escalafonario
        /// </summary>
        /// <param name="id">Identificador del perfil de reporte escalafonario</param>
        /// <returns></returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var scaleReportProfile = await _scaleReportProfileService.Get(id);
            if (scaleReportProfile == null) return BadRequest("No se encontró el perfil del reporte escalafonario");
            await _scaleReportProfileService.Delete(scaleReportProfile);
            return Ok();
        }


    }
}
