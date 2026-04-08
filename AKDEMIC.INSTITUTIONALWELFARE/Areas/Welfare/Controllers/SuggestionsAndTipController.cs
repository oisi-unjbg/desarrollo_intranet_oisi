using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.ENTITIES.Models.Intranet;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Models.SuggestionTipViewModels;
using AKDEMIC.SERVICE.Services.Intranet.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Welfare.Controllers
{
    [Authorize(Roles = 
        ConstantHelpers.ROLES.SUPERADMIN + "," + 
        ConstantHelpers.ROLES.SOCIAL_SERVICE + "," +
        ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE)]
    [Area("Welfare")]
    [Route("welfare/sugerencias-y-tips")]
    public class SuggestionsAndTipController : BaseController
    {
        private readonly ISuggestionsAndTipService _suggestionsAndTipService;
        private readonly IWelfareCategoryService _welfareCategoryService;
        public SuggestionsAndTipController( IWelfareCategoryService welfareCategoryService, UserManager<ApplicationUser> userManager, ISuggestionsAndTipService suggestionsAndTipService) : base(userManager)
        {
            _suggestionsAndTipService = suggestionsAndTipService;
            _welfareCategoryService = welfareCategoryService;
        }
        
        /// <summary>
        /// Obtiene la vista inicial de sugerencias y tips
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene la vista parcial de las sugerencias y consejos segun la categorya de bienestar
        /// </summary>
        /// <param name="welfareCategoryId">Identificador de la categoria de bienestar</param>
        /// <returns>Retorna una vista parcial</returns>
        [HttpGet("vista")]
        public async Task<IActionResult> _SuggestionAndTips(Guid? welfareCategoryId)
        {
            var result = await _suggestionsAndTipService.GetSuggestionAndTipsByWelfareCategory(welfareCategoryId);
            return PartialView(result);
        }

        /// <summary>
        /// Obtiene las categorias de bienestar
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("categorias-bienestar-select2")]
        public async Task<IActionResult> WelfareCategoriesSelect2()
        {
            var result = await _welfareCategoryService.WelfareCategoriesSelect2(true);
            return Ok(result);

        }
        /// <summary>
        /// Agrega una nueva sugerencia y consejo
        /// </summary>
        /// <param name="model">Modelo que contiene la sugerencia o consejo</param>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpPost("agregar-sugerencia-tip")]
        public async Task<IActionResult> AddSuggestionAndTip(SuggestionTipViewModel model)
        {
            var suggestionAndTip = new SuggestionAndTip
            {
                Description = model.Description,
                GeneralTitle = model.GeneralTitle,
                Title = model.Title,
                Type = model.Type,
                WelfareCategoryId = model.WelfareCategoryId
            };
            await _suggestionsAndTipService.Insert(suggestionAndTip);
            return Ok();
        }
        /// <summary>
        /// Obtiene el detalle de la sugerencia o consejo especificado
        /// </summary>
        /// <param name="suggestionAndTipId">Identificador de la sugerencia o consejo</param>
        /// <returns>Retorna una vista</returns>
        [HttpGet("detalle/{suggestionAndTipId}")]
        public async Task<IActionResult> SuggestionAndTipDetail(Guid suggestionAndTipId)
        {
            var suggestionAndTip = await _suggestionsAndTipService.Get(suggestionAndTipId);
            var suggestionTipViewModel = new SuggestionTipViewModel
            {
                Description= suggestionAndTip.Description,
                GeneralTitle = suggestionAndTip.GeneralTitle,
                Title = suggestionAndTip.Title
            };
            return View(suggestionTipViewModel);
        }

    }
    
}
