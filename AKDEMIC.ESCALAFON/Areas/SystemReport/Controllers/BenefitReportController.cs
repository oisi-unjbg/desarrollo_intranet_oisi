using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ESCALAFON.Areas.SystemReport.Controllers
{
    [Area("SystemReport")]
    [Route("reportes/beneficios")]
    [Authorize(Roles = SuperAdminOrEscalafonAdmin + "," + Helpers.ConstantHelpers.ROLES.REPORT_QUERIES + "," + Helpers.ConstantHelpers.ROLES.ESCALAFON_ASSISTANT)]
    public class BenefitReportController : BaseController
    {
        private readonly IScaleResolutionService _scaleResolutionService;

        public BenefitReportController(
            IUserService userService,
            IDataTablesService dataTablesService,
            IScaleResolutionService scaleResolutionService
        ) :base(dataTablesService , userService)
        {
            _scaleResolutionService = scaleResolutionService;
        }

        /// <summary>
        /// Obtiene los usuarios con Beneficios, Bonificación Familiar, Pensiones, Quinquenios o Reconocimiento por tiempo de servicios
        /// </summary>
        /// <param name="searchValue">Texto de busqueda</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("usuarios/datatable")]
        public async Task<IActionResult> GetScaleBenefitDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userService.GetScaleBenefitDatatable(sentParameters, searchValue);

            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista inicial del reporte
        /// </summary>
        /// <returns>Retorna una vista</returns>
        [HttpGet]
        public IActionResult Index() => View();

        /// <summary>
        /// Obtiene la lista de beneficios pero por usuario especificado
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns>Retorna un objeto con la estructura de una tabla</returns>
        [HttpGet("usuario/{id}/beneficios/datatable")]
        public async Task<IActionResult> GetContractsDatatable(string id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _scaleResolutionService.GetBenefitsByUserDatatable(sentParameters, id);
            return Ok(result);
        }

        /// <summary>
        /// Obtiene la vista del detalle del reporte de beneficios del usuario
        /// </summary>
        /// <param name="id">Identificador del usuario</param>
        /// <returns>Retorna una vista o redirecciona e caso de error</returns>
        [HttpGet("usuario/{id}/detalle")]
        public async Task<IActionResult> Detail(string id)
        {
            try
            {
                var user = await _userService.Get(id);


                var viewModel = new ViewModels.Contract.DetailViewModel
                {
                    Id = id,
                    UserName = user.FullName,
                };

                return View(viewModel);
            }
            catch (Exception)
            {
                ShowErrorToastMessage();
                return RedirectToAction("Index", "Home");
            }

        }
    }
}
