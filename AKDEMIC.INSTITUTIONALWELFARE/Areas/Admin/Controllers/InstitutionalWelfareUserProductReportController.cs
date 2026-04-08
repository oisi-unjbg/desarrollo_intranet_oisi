using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.INSTITUTIONAL_WELFARE)]
    [Area("Admin")]
    [Route("admin/bienes/reportes")]
    public class InstitutionalWelfareUserProductReportController : BaseController
    {
        private readonly IInstitutionalWelfareUserProductService _institutionalWelfareUserProductService;

        public InstitutionalWelfareUserProductReportController(IDataTablesService dataTablesService, IInstitutionalWelfareUserProductService institutionalWelfareUserProductService) : base(dataTablesService)
        {
            _institutionalWelfareUserProductService = institutionalWelfareUserProductService;
        }

        /// <summary>
        /// Obtiene la vista inicial de los reportes para los bienes
        /// </summary>
        /// <returns>Retorna una vista</returns>
        public IActionResult Index()
        {
            return View();
        }

        /// <summary>
        /// Obtiene los datos del reporte de los bienes
        /// </summary>
        /// <returns>Retorna un Codigo de Estado HTTP 200 o Codigo de Estado HTTP 400</returns>
        [HttpGet("obtener-datos")]
        public async Task<IActionResult> GetData()
        {
            var result = await _institutionalWelfareUserProductService.GetReport();
            return Ok(result);
        }

    }
}
