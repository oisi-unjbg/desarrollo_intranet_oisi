using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.EconomicActivityViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOBEXCHANGE_COORDINATOR)]
    [Area("Admin")]
    [Route("admin/actividad-economica")]
    public class EconomicActivityController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IEconomicActivityService _economicActivityService;
        private readonly IEconomicActivityDivisionService _economicActivityDivisionService;
        private readonly ICompanyService _companyService;

        public EconomicActivityController(
            IDataTablesService dataTablesService,
            IEconomicActivityService economicActivityService,
            IEconomicActivityDivisionService economicActivityDivisionService,
            ICompanyService companyService
        ) : base()
        {
            _dataTablesService = dataTablesService;
            _economicActivityService = economicActivityService;
            _economicActivityDivisionService = economicActivityDivisionService;
            _companyService = companyService;
        }
        /// <summary>
        /// Obtiene la vista inicial de la gestion de actividades economicas
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene una lista de las actividades economicas
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de la tabla</returns>
        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetEconomicActivitiesTypes(Guid? economicActivityDivisionId = null, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _economicActivityService.GetEcnomicActivityDatatable(sentParameters, economicActivityDivisionId, searchValue);

            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Save(EconomicActivityViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimCode = viewModel.Code.Trim();

            if (await _economicActivityService.ExistCode(trimCode)) return BadRequest("Ya existe una actividad económica con este código");

            var economicActivity = new EconomicActivity
            {
                Code = trimCode,
                Name = viewModel.Name,
                EconomicActivityDivisionId = viewModel.EconomicActivityDivisionId
            };

            await _economicActivityService.Insert(economicActivity);

            return Ok();
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var economicActivity = await _economicActivityService.Get(id);

            if (economicActivity == null) return BadRequest();

            Guid? economicActivityDivisionId = null;
            Guid? economicActivitySectionId = null;

            if (economicActivity.EconomicActivityDivisionId != null)
            {
                economicActivityDivisionId = economicActivity.EconomicActivityDivisionId.Value;
                economicActivitySectionId = (await _economicActivityDivisionService.Get(economicActivity.EconomicActivityDivisionId.Value)).EconomicActivitySectionId;
            }


            var result = new
            {
                economicActivity.Id,
                economicActivity.Code,
                economicActivity.Name,
                economicActivityDivisionId,
                economicActivitySectionId
            };

            return Ok(result);
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(EconomicActivityEditViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimCode = viewModel.Code.Trim();

            if (await _economicActivityService.ExistCode(trimCode, viewModel.Id)) return BadRequest("Ya existe una actividad económica con este código");

            var economicActivity = await _economicActivityService.Get(viewModel.Id);

            economicActivity.Code = trimCode;
            economicActivity.Name = viewModel.Name;
            economicActivity.EconomicActivityDivisionId = viewModel.EconomicActivityDivisionId;

            await _economicActivityService.Update(economicActivity);

            return Ok();
        }


        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var economicActivity = await _economicActivityService.Get(id);
            if (economicActivity == null) return BadRequest("No se encontró la actividad económica");

            await _economicActivityService.Delete(economicActivity);
            return Ok();
        }
    }
}
