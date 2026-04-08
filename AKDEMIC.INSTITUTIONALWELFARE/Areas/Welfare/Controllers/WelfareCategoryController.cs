using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.WelfareCategoryViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Controllers
{
    [Authorize(Roles = 
        ConstantHelpers.ROLES.SUPERADMIN + "," + 
        ConstantHelpers.ROLES.SOCIAL_SERVICE + "," +
        ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE)]
    [Area("Welfare")]
    [Route("welfare/categorias")]
    public class WelfareCategoryController : BaseController
    {
        private readonly IWelfareCategoryService _welfareCategoryService;
        public WelfareCategoryController(IWelfareCategoryService welfareCategoryService, IDataTablesService dataTablesService) : base(dataTablesService)
        {
            _welfareCategoryService = welfareCategoryService;
        }

        /// <summary>
        /// Obtiene la vista inicial de las categorias
        /// </summary>
        /// <returns>Retorna uan vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        #region ACTIONS

        /// <summary>
        /// Obtiene el detalle de la categoria de bienestar
        /// </summary>
        /// <param name="id">Identificador de la categoria de bienestar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-categoria/{id}")]
        public async Task<IActionResult> GetWelfareCategory(Guid id)
        {
            var welfareCategory = await _welfareCategoryService.Get(id);
            return Ok(welfareCategory);
        }

        /// <summary>
        /// Agrega una nueva categoria de bienestar
        /// </summary>
        /// <param name="model">Modelo que contiene la categoria de bienestar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("agregar-categoria")]
        public async Task<IActionResult> AddWelfareCategory(WelfareCategoryViewModel model)
        {
            var welfareCategory = new WelfareCategory
            {
                Name = model.Name,
                ColorRGB = model.ColorRGB
            };
            await _welfareCategoryService.Insert(welfareCategory);
            return Ok();
        }

        /// <summary>
        /// Edita la categoria de bienestar
        /// </summary>
        /// <param name="model">Modelo que contiene la categoria de bienestar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("editar-categoria")]
        public async Task<IActionResult> EditWelfareCategory(WelfareCategoryViewModel model)
        {
            var welfareCategory = await _welfareCategoryService.Get(model.Id);
            welfareCategory.Name = model.Name;
            welfareCategory.ColorRGB = model.ColorRGB;
            await _welfareCategoryService.Update(welfareCategory);
            return Ok();
        }

        /// <summary>
        /// Elimina la categoria de bienestar
        /// </summary>
        /// <param name="model">Modelo que contiene la categoria de bienestar</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("eliminar-categoria")]
        public async Task<IActionResult> DeleteWelfareCategory(WelfareCategoryViewModel model)
        {
            var welfareCategory = await _welfareCategoryService.Get(model.Id);
            await _welfareCategoryService.Delete(welfareCategory);
            return Ok();
        }
        #endregion


        #region DATATABLES

        /// <summary>
        /// Obtiene una lista de las categorias de bienestar
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("obtener-lista-categorias")]
        public async Task<IActionResult> GetWelfareCategoriesDatatable(string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _welfareCategoryService.GetWelfareCategories(sentParameters, searchValue);

            return Ok(result);
        }
        #endregion


    }
}
