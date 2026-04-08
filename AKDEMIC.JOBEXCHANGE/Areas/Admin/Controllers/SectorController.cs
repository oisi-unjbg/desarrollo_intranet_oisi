using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.SectorViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/gestion-de-sectores")]
    public class SectorController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ISectorService _SectorService;
        private readonly ICompanyService _companyService;

        public SectorController(
            IDataTablesService dataTablesService,
            ISectorService SectorService,
            ICompanyService companyService
        ) : base()
        {
            _dataTablesService = dataTablesService;
            _SectorService = SectorService;
            _companyService = companyService;
        }

        /// <summary>
        /// Obtiene la vista inicial de gestion de sectores
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }


        /// <summary>
        /// Obtiene una lista de sectores registrados
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-sectores")]
        public async Task<IActionResult> GetSectors(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _SectorService.GetSectorsDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Agrega un nuevo sector
        /// </summary>
        /// <param name="model">Modelo que contiene el nuevo sector a agregar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar-sector")]
        public async Task<IActionResult> SaveSector(SectorViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest("Hubo un problema al momento de agregar el registro");
            }
            var newSector = new Sector
            {
                Description = model.Name
            };
            await _SectorService.Insert(newSector);
            return Ok();
        }
        /// <summary>
        /// Elimina un sector en especifico
        /// </summary>
        /// <param name="id">Identificador del sector</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-sector/{id}")]
        public async Task<IActionResult> DeleteSector(Guid id)
        {
            if (id == null)
            {
                return BadRequest("El registro seleccionado no existe");
            }
            var Sector = await _SectorService.Get(id);

            if (!await _companyService.GetBySector(id))
            {
                await _SectorService.Delete(Sector);
                return Ok();
            }
            else
            {
                return BadRequest("Existe data relacionada");
            }

        }

        /// <summary>
        /// Obtiene la informacion de un sector
        /// </summary>
        /// <param name="id">Identificador del sector</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-sector/{id}")]
        public async Task<IActionResult> GetSector(Guid id)
        {
            var sector = await _SectorService.Get(id);

            if (sector == null)
            {
                return BadRequest("La registro seleccionado no existe");
            }

            var result = new
            {
                sector.Description,
                sector.Id
            };

            return Ok(result);
        }

        /// <summary>
        /// Edita la información de un sector
        /// </summary>
        /// <param name="model">Modelo que contiene los campos a editar del sector</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-sector")]
        public async Task<IActionResult> EditSector(SectorViewModel model)
        {
            var sector = await _SectorService.Get(model.Id);
            if (sector == null)
            {
                return BadRequest("No se enecontro el sector");
            }

            sector.Description = model.Name;

            await _SectorService.Update(sector);
            return Ok();

        }
    }
}
