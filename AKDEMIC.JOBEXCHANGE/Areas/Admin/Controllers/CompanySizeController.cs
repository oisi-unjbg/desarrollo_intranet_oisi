using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.CompanySizeViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/gestion-de-tamano-de-empresas")]
    public class CompanySizeController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ICompanySizeService _companySizeService;
        private readonly ICompanyService _companyService;

        public CompanySizeController(
            IDataTablesService dataTablesService,
            ICompanySizeService companySizeService,
            ICompanyService companyService
        ) : base()
        {
            _dataTablesService = dataTablesService;
            _companySizeService = companySizeService;
            _companyService = companyService;
        }

        /// <summary>
        /// Obtiene la vista inicial para gestionar el tamaño de una empresa
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de los tamaños de una empresa
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-tamano-empresas")]
        public async Task<IActionResult> GetCompanySizes(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _companySizeService.GetCompanySizeDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Crea un nuevo registro de tamaño de una empresa
        /// </summary>
        /// <param name="model">Modelo que contiene el nuevo tamaño de empresa</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar-tamano-empresa")]
        public async Task<IActionResult> SaveCompanySize(CompanySizeViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest("Hubo un problema al momento de agregar el registro");
            }
            var newCompanySize = new CompanySize
            {
                Name = model.Name
            };
            await _companySizeService.Insert(newCompanySize);
            return Ok();
        }

        /// <summary>
        /// Elimina el registro de tamaño de empresa especifico
        /// </summary>
        /// <param name="id">Identificador del tamaño de empresa</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-tamano-empresa/{id}")]
        public async Task<IActionResult> DeleteCompanySize(Guid id)
        {
            if (id == null)
            {
                return BadRequest("El registro seleccionado no existe");
            }
            var companySize = await _companySizeService.Get(id);
            if (!await _companyService.GetByCompanySize(id))
            {
                await _companySizeService.Delete(companySize);
                return Ok();
            }
            else
            {
                return BadRequest("Existe data relacionada");
            }  
        }

        /// <summary>
        /// Obtiene el registro del tamaño de empresa especificado
        /// </summary>
        /// <param name="id">Identificador del tamaño de empresa</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-tamano-empresa/{id}")]
        public async Task<IActionResult> GetCompanySize(Guid id)
        {
            if (id == null)
            {
                return BadRequest("La registro seleccionado no existe");
            }
            var ability = await _companySizeService.Get(id);
            return Ok(ability);
        }

        /// <summary>
        /// Edita el tamaño de empresa
        /// </summary>
        /// <param name="model">Modelo que contiene el tamaño de empresa a editar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-tamano-empresa")]
        public async Task<IActionResult> EditCompanySize(CompanySizeViewModel model)
        {
            var companySize = await _companySizeService.Get(model.Id);
            companySize.Name = model.Name;
            await _companySizeService.Update(companySize);
            return Ok();
        }
    }
}
