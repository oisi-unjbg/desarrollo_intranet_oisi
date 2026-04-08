using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.InstitutionalWelfare;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.CategorizationLevelViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.InstitutionalWelfareProductViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE)]
    [Area("Admin")]
    [Route("admin/gestion-de-bienes")]
    public class InstitutionalWelfareProductController : BaseController
    {
        private readonly IInstitutionalWelfareProductService _institutionalWelfareProductService;
        private readonly IInstitutionalWelfareUserProductService _institutionalUserWelfareProductService;

        public InstitutionalWelfareProductController(IInstitutionalWelfareProductService institutionalWelfareProductService,
            IInstitutionalWelfareUserProductService institutionalUserWelfareProductService,
            IDataTablesService dataTablesService) : base(dataTablesService)
        {
            _institutionalWelfareProductService = institutionalWelfareProductService;
            _institutionalUserWelfareProductService = institutionalUserWelfareProductService;
        }

        /// <summary>
        /// Obtiene la vista inicial de gestion de bienes
        /// </summary>
        /// <returns>Retorna la vista inicial</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de los bienes registrados en bienestar institucional
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-bienes")]
        public async Task<IActionResult> GetInstitutionalWelfareProducts(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _institutionalWelfareProductService.GetInstitutionalWelfareProductDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Guarda un nuevo Bien para el bienestar institucional
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros del Bien para bienestar institucional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("guardar-bien")]
        public async Task<IActionResult> SaveInstitutionalWelfareProduct(InstitutionalWelfareProductViewModel model)
        {
            if (String.IsNullOrEmpty(model.Name))
            {
                return BadRequest("La descripción no puede estar vacía");
            }
            var entity = new InstitutionalWelfareProduct
            {
                Name = model.Name
            };
            await _institutionalWelfareProductService.Insert(entity);
            return Ok();
        }

        /// <summary>
        /// Edita un Bien para el bienestar institucional
        /// </summary>
        /// <param name="model">Modelo que contiene los parametros del Bien para bienestar institucional</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-bien")]
        public async Task<IActionResult> UpdateInstitutionalWelfareProduct(InstitutionalWelfareProductViewModel model)
        {
            if (String.IsNullOrEmpty(model.Name))
            {
                return BadRequest("La descripción no puede estar vacía");
            }

            var product = await _institutionalWelfareProductService.Get(model.Id);
            product.Name = model.Name;
            await _institutionalWelfareProductService.Update(product);
            return Ok();
        }
        /// <summary>
        /// Elimina un Bien del bienestar institucional
        /// </summary>
        /// <param name="id">Identificador del bien</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-bien/{id}")]
        public async Task<IActionResult> DeleteInstitutionalWelfareProduct(Guid id)
        {
            if (id == null)
            {
                return BadRequest("El bien seleccionado no existe");
            }
            var product = await _institutionalWelfareProductService.Get(id);
            if (!await _institutionalUserWelfareProductService.ExistByProduct(id))
            {
                await _institutionalWelfareProductService.Delete(product);
                return Ok();
            }
            else
            {
                return BadRequest("Existe data relacionada");
            }
        }

        /// <summary>
        /// Obtieen la informacion de un Bien del bienestar institucional
        /// </summary>
        /// <param name="id">Identificador del bien</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-bien/{id}")]
        public async Task<IActionResult> GetInstitutionalWelfareProduct(Guid id)
        {
            var entity = await _institutionalWelfareProductService.Get(id);
            return Ok(entity);
        }

    }
}
