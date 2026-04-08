using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.CompanyTypeViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/gestion-de-tipo-de-empresas")]
    public class CompanyTypeController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly ICompanyTypeService _companyTypeService;
        private readonly ICompanyService _companyService;

        public CompanyTypeController(
            IDataTablesService dataTablesService,
            ICompanyTypeService companyTypeService,
            ICompanyService companyService
        ) : base()
        {
            _dataTablesService = dataTablesService;
            _companyTypeService = companyTypeService;
            _companyService = companyService;
        }
        /// <summary>
        /// Obtiene la vista inicial para la gestion del tipo empresa
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }
        /// <summary>
        /// Obtiene una lista de los tipos de empresa
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-tipo-empresas")]
        public async Task<IActionResult> GetCompanyTypes(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _companyTypeService.GetCompanyTypeDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Registra un nuevo tipo de empresa
        /// </summary>
        /// <param name="model">Modelo que contiene el nuevo tipo de empresa</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar-tipo-empresa")]
        public async Task<IActionResult> SaveCompanyType(CompanyTypeViewModel model)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest("Hubo un problema al momento de agregar el registro");
            }
            var newCompanyType = new CompanyType
            {
                Name = model.Name
            };
            await _companyTypeService.Insert(newCompanyType);
            return Ok();
        }

        /// <summary>
        /// Elimina un tipo de empresa
        /// </summary>
        /// <param name="id">Identificador del tipo de empresa</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-tipo-empresa/{id}")]
        public async Task<IActionResult> DeleteCompanyType(Guid id)
        {
            if (id == null)
            {
                return BadRequest("El registro seleccionado no existe");
            }
            var companyType = await _companyTypeService.Get(id);
            if (!await _companyService.GetByCompanyType(id))
            {
                await _companyTypeService.Delete(companyType);
                return Ok();
            }
            else
            {
                return BadRequest("Existe data relacionada");
            }
        }

        /// <summary>
        /// Obtiene el tipo de empresa
        /// </summary>
        /// <param name="id">Identificador del tipo de empresa</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-tipo-empresa/{id}")]
        public async Task<IActionResult> GetCompanyType(Guid id)
        {
            if (id == null)
            {
                return BadRequest("La registro seleccionado no existe");
            }
            var ability = await _companyTypeService.Get(id);
            return Ok(ability);
        }

        /// <summary>
        /// Edita el tipo de empresa
        /// </summary>
        /// <param name="model">Modelo del tipo de empresa</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-tipo-empresa")]
        public async Task<IActionResult> EditCompanyType(CompanyTypeViewModel model)
        {
            var companyType = await _companyTypeService.Get(model.Id);
            companyType.Name = model.Name;
            await _companyTypeService.Update(companyType);
            return Ok();
        }
    }
}
