using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Scale.Entities;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.BenefitTypeViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Route("admin/tipos-de-beneficios")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    public class BenefitTypeController : BaseController
    {
        private readonly IBenefitTypeService _benefitTypeService;

        public BenefitTypeController(
            IDataTablesService dataTablesService,
            IBenefitTypeService benefitTypeService
        ) :base(dataTablesService)
        {
            _benefitTypeService = benefitTypeService;
        }

        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene los tipos de beneficios filtrados por los parametros de busqueda
        /// </summary>
        /// <param name="searchValue">Texto para filtrar</param>
        /// <returns>Devuelve un objeto con la data de los tipos de beneficios para mostrar en la tabla</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _benefitTypeService.GetAllBenefitsDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        /// <summary>
        /// Agrega un tipo de beneficio
        /// </summary>
        /// <param name="viewModel">Model del tipo de beneficio</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [HttpPost("agregar")]
        public async Task<IActionResult> Add(BenefitTypeViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimName = viewModel.Name.Trim();

            if (await _benefitTypeService.AnyByName(trimName)) return BadRequest("Ya existe un Tipo de Beneficio con este Nombre");

            var benefitType = new BenefitType
            {
                Name = trimName
            };

            await _benefitTypeService.Insert(benefitType);

            return Ok();
        }

        /// <summary>
        /// Devuelve el detalle de un tipo de beneficio
        /// </summary>
        /// <param name="id">Identificador del tipo de beneficio</param>
        /// <returns>Objeto que contiene el detalle del tipo de beneficio</returns>
        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var benefitType = await _benefitTypeService.Get(id);

            if (benefitType == null) return BadRequest("Sucedio un error");

            var result = new
            {
                benefitType.Id,
                benefitType.Name
            };

            return Ok(result);
        }

        /// <summary>
        /// Actualiza un tipo de beneficio basado en un Modelo
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los campos a actualizar del tipo de beneficio</param>
        /// <returns>Devuelve un ok o badrequest dependiendo si se logro editar o no el tipo de beneficio</returns>
        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(BenefitTypeViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimName = viewModel.Name.Trim();

            if (await _benefitTypeService.AnyByName(trimName, viewModel.Id)) return BadRequest("Ya existe un Tipo de Beneficio con este Nombre");

            var benefitType = await _benefitTypeService.Get(viewModel.Id);

            benefitType.Name = trimName;

            await _benefitTypeService.Update(benefitType);

            return Ok();
        }

        /// <summary>
        /// Elimina un tipo de beneficio
        /// </summary>
        /// <param name="id">Identificador del tipo de beneficio</param>
        /// <returns>Devuelve un ok o badrequest</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var benefitType = await _benefitTypeService.Get(id);

            if (benefitType == null)
                return BadRequest("No se encontró el tipo de beneficio");
            await _benefitTypeService.Delete(benefitType);

            return Ok();
        }
    }
}
