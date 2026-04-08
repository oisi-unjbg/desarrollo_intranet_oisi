using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.InstitutionalWelfare;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Models.CategorizationLevelViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE + "," + ConstantHelpers.ROLES.ADMIN_SOCIAL_WORKER)]
    [Area("Admin")]
    [Route("admin/niveles-de-categorizacion")]
    public class CategorizationLevelController : BaseController
    {
        private readonly ICategorizationLevelHeaderService _categorizationLevelHeaderService;
        private readonly ICategorizationLevelService _categorizationLevelService;

        public CategorizationLevelController(ICategorizationLevelHeaderService categorizationLevelHeaderService,ICategorizationLevelService categorizationLevelService, IDataTablesService dataTablesService) : base(dataTablesService)
        {
            _categorizationLevelHeaderService = categorizationLevelHeaderService;
            _categorizationLevelService = categorizationLevelService;
        }

        /// <summary>
        /// Obtiene la vista inicial de los niveles de categorización
        /// </summary>
        /// <returns>Retorna uan vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la vista de detalle de un nivel de categorizacion en especifico
        /// </summary>
        /// <param name="id">Identificador del nivel de categorización</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("detalle/{id}")]
        public IActionResult Detail(Guid id)
        {
            return View(id);
        }

        #region nivel_categorizaciones_detalle
        /// <summary>
        /// Obtiene la lista de los niveles de categorización segun el filtro
        /// </summary>
        /// <param name="categorizationLevelHeaderId">Identificador de la cabecera del nivel de categorización</param>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-niveles")]
        public async Task<IActionResult> GetCategorizationLevelDatatable(Guid categorizationLevelHeaderId, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _categorizationLevelService.GetCategorizationLevelDatatable(sentParameters, categorizationLevelHeaderId, searchValue);
            return Ok(result);
        }

        #region ACTIONS

        [HttpGet("obtener-categorizacion/{id}")]
        public async Task<IActionResult> GetCategorizationLevel(Guid id)
        {
            var result = await _categorizationLevelService.Get(id);
            return Ok(result);
        }

        [HttpPost("agregar-categorizacion")]
        public async Task<IActionResult> AddCategorizationLevel(CategorizationViewModel model)
        {
            if (model.Max < model.Min)
            {
                return BadRequest("El valor máximo no puede ser menor que el valor mínimo indicado");
            }
            //var maxValue = await _categorizationLevelService.FirstElementWithMax(model.CategorizationLevelHeaderId);
            //if (maxValue != null)
            //{
            //    if (model.Min != maxValue.Max + 1)
            //    {
            //        return BadRequest($"El valor mínimo debe empezar por {maxValue.Max + 1}");
            //    }
            //}
            if (!await _categorizationLevelService.ValidateValues(model.CategorizationLevelHeaderId,model.Min, model.Max))
            {
                return BadRequest($"No se permite el cruce de rangos");
            }
            var categorizationLevel = new CategorizationLevel
            {
                Name = model.Name,
                Max = model.Max,
                Min = model.Min,
                CategorizationLevelHeaderId = model.CategorizationLevelHeaderId
            };
            await _categorizationLevelService.Insert(categorizationLevel);
            return Ok();
        }

        [HttpPost("editar-categorizacion")]
        public async Task<IActionResult> EditCategorizationLevel(CategorizationViewModel model)
        {

            var categorizationLevel = await _categorizationLevelService.Get(model.Id);
            if (model.Max < model.Min)
            {
                return BadRequest("El valor máximo no puede ser menor que el valor mínimo indicado");
            }
            if (!await _categorizationLevelService.ValidateValues(categorizationLevel.CategorizationLevelHeaderId, model.Min, model.Max, categorizationLevel.Id))
            {
                return BadRequest($"No se permite el cruce de rangos");
            }

            categorizationLevel.Name = model.Name;
            categorizationLevel.Min = model.Min;
            categorizationLevel.Max = model.Max;
            
            await _categorizationLevelService.Update(categorizationLevel);
            return Ok();
        }

        [HttpPost("eliminar-categorizacion")]
        public async Task<IActionResult> DeleteCategorizationLevel(CategorizationViewModel model)
        {
            var studentRubric = await _categorizationLevelService.Get(model.Id);
            await _categorizationLevelService.Delete(studentRubric);
            return Ok();
        }
        #endregion
        #endregion
        #region nivel_categorizaciones_cabecera
        /// <summary>
        /// Obtiene una lista de los niveles de cabecera de categorización 
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-niveles-cabecera")]
        public async Task<IActionResult> GetCategorizationLevelHeaderDatatable(string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _categorizationLevelHeaderService.GetCategorizationLevelHeaderDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        #region ACTIONS

        [HttpGet("obtener-categorizacion-cabecera/{id}")]
        public async Task<IActionResult> GetCategorizationLevelHeader(Guid id)
        {
            var result = await _categorizationLevelHeaderService.Get(id);
            return Ok(result);
        }

        [HttpPost("agregar-categorizacion-cabecera")]
        public async Task<IActionResult> AddCategorizationLevelHeader(CategorizationLevelHeaderViewModel model)
        {
            
            var categorizationLevelHeader = new CategorizationLevelHeader
            {
                Description = model.Description,
                Abbreviation = model.Abbreviation
                
            };
            await _categorizationLevelHeaderService.Insert(categorizationLevelHeader);
            return Ok();
        }

        [HttpPost("editar-categorizacion-cabecera")]
        public async Task<IActionResult> EditCategorizationLevelHeader(CategorizationLevelHeaderViewModel model)
        {
           
            var categorizationLevelHeader = await _categorizationLevelHeaderService.Get(model.Id);
            categorizationLevelHeader.Description = model.Description;
            categorizationLevelHeader.Abbreviation = model.Abbreviation;
            await _categorizationLevelHeaderService.Update(categorizationLevelHeader);
            return Ok();
        }

        [HttpPost("eliminar-categorizacion-cabecera")]
        public async Task<IActionResult> DeleteCategorizationLevelHeader(CategorizationLevelHeaderViewModel model)
        {
            var categorizationLevelHeader = await _categorizationLevelHeaderService.Get(model.Id);
            await _categorizationLevelHeaderService.Delete(categorizationLevelHeader);
            return Ok();
        }
        #endregion
        #endregion

    }
}
