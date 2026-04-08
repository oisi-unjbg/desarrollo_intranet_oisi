using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.DOCUMENTARYPROCEDURE.Helpers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.ViewModels.UITViewModels;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.CORE.Services;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.DOCUMENTARY_PROCEDURE_ADMIN)]
    [Area("Admin")]
    [Route("admin/uits")]
    public class UITController : Controller
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IUITService _uitService;

        public UITController(IDataTablesService dataTablesService, IUITService uitService)
        {
            _dataTablesService = dataTablesService;
            _uitService = uitService;
        }

        /// <summary>
        /// Obtiene el listado del valor de las UIT por año
        /// </summary>
        /// <returns>Retorna la vista</returns>
        public IActionResult Index()
        {
            var uitViewModel = new UITViewModel
            {
                Year = DateTime.UtcNow.Year
            };

            return View(uitViewModel);
        }

        /// <summary>
        /// Obtiene el listado de las UIT's
        /// </summary>
        /// <returns>Retorna un OK</returns>
        [Route("get")]
        public async Task<IActionResult> GetUITs()
        {
            var result = await _uitService.GetAll();

            return Ok(result);
        }

        /// <summary>
        /// Obtiene el listado de las UIT's para ser usado en tablas
        /// </summary>
        /// <param name="searchValue">Texto de búsqueda</param>
        /// <returns>Retorna un OK</returns>
        [Route("datatable/get")]
        public async Task<IActionResult> GetUITsDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _uitService.GetUITsDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Método para crear una UIT
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la UIT</param>
        /// <returns>Retorna un OK o BadRequest</returns>
        [Route("crear/post")]
        [HttpPost]
        public async Task<IActionResult> CreateUIT(UITViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var uitAny = await _uitService.AnyUITByYear(DateTime.UtcNow.Year);

            if (uitAny)
            {
                return BadRequest("Ya existe un valor para el año seleccionado");
            }

            var uit = new UIT
            {
                Value = model.Value,
                Year = DateTime.UtcNow.Year
            };

            await _uitService.Insert(uit);

            return Ok();
        }

        /// <summary>
        /// Método para editar una UIT
        /// </summary>
        /// <param name="model">Objeto que contiene los datos actualizados de la UIT</param>
        /// <returns>Retorna un OK o BadRequest</returns>
        [Route("editar/post")]
        [HttpPost]
        public async Task<IActionResult> UpdateUIT(UITViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest();
            }

            var uit = await _uitService.Get(model.Id);
            uit.Value = model.Value;
            uit.Year = model.Year;

            await _uitService.Update(uit);

            return Ok();
        }

        /// <summary>
        /// Método para eliminar una UIT
        /// </summary>
        /// <param name="model">Objeto que contiene los datos de la UIT a eliminar</param>
        /// <returns>Retorna un Ok o BadRequest</returns>
        [Route("eliminar/post")]
        [HttpPost]
        public async Task<IActionResult> DeleteUIT(UITViewModel model)
        {
            var uit = await _uitService.Get(model.Id);

            await _uitService.Delete(uit);

            return Ok();
        }
    }
}
