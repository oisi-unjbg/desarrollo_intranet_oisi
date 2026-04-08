using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.LicenseResolutionTypeViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/tipos-de-licencia-de-autorizacion")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class LicenseResolutionTypeController : BaseController
    {
        private readonly ILicenseResolutionTypeService _licenseResolutionTypeService;

        public LicenseResolutionTypeController(
            IDataTablesService dataTablesService,
            ILicenseResolutionTypeService licenseResolutionTypeService
        ) :base(dataTablesService)
        {
            _licenseResolutionTypeService = licenseResolutionTypeService;
        }

        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la tabla para el tipo de Licencias/Permisos de Autorización
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Devuelve un objeto con la informacion del tipo de licencias o permisos</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _licenseResolutionTypeService.GetAllLicenseDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Agrega un tipo de licencia
        /// </summary>
        /// <param name="viewModel">Modelo del tipo de licencia a agregar</param>
        /// <returns>Devuelve un ok o BadRequest</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(LicenseResolutionTypeViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimName = viewModel.Name.Trim();

            if (await _licenseResolutionTypeService.AnyByName(trimName)) return BadRequest("El nombre del tipo de licencia ya existe");

            var licenseResolutionType = new LicenseResolutionType
            {
                Name = trimName
            };

            await _licenseResolutionTypeService.Insert(licenseResolutionType);

            return Ok();
        }

        /// <summary>
        /// Obtiene el detalle del tipo de licencia
        /// </summary>
        /// <param name="id">Identificador del tipo de licencia</param>
        /// <returns>Objeto con el detalle del tipo de licencia</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var licenseResolutionType = await _licenseResolutionTypeService.Get(id);

            if (licenseResolutionType == null) return BadRequest("No se encontró el tipo de licencia");

            var result = new
            {
                licenseResolutionType.Id,
                licenseResolutionType.Name
            };

            return Ok(result);
        }

        /// <summary>
        /// Actualiza el Tipo de licencia
        /// </summary>
        /// <param name="viewModel">Modelo con los datos a modificar del tipo de licencia</param>
        /// <returns>devuelve ok o badrequest</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(LicenseResolutionTypeViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimName = viewModel.Name.Trim();

            if (await _licenseResolutionTypeService.AnyByName(trimName,viewModel.Id)) return BadRequest("El nombre del tipo de licencia ya existe");

            var licenseResolutionType = await _licenseResolutionTypeService.Get(viewModel.Id);

            licenseResolutionType.Name = trimName;

            await _licenseResolutionTypeService.Update(licenseResolutionType);

            return Ok();
        }

        /// <summary>
        /// Elimina un tipo de licencia
        /// </summary>
        /// <param name="id">Identificador del tipo de licencia</param>
        /// <returns>Devuelve ok o badrequest</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var licenseResolutionType = await _licenseResolutionTypeService.Get(id);

            if (licenseResolutionType == null) return BadRequest("No se encontró el tipo de licencia");

            await _licenseResolutionTypeService.Delete(licenseResolutionType);
            return Ok();
        }
    }
}
