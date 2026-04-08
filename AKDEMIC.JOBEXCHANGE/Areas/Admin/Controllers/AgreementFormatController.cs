using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.DEAN_SECRETARY)]
    [Area("Admin")]
    [Route("admin/formato-convenio")]
    public class AgreementFormatController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IAgreementFormatService _agreementFormatService;
        public AgreementFormatController(
            IDataTablesService dataTablesService,
            IAgreementFormatService agreementFormatService
        )
        {
            _dataTablesService = dataTablesService;
            _agreementFormatService = agreementFormatService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _agreementFormatService.GetAllAgreementFormatDatatable(sentParameters, ConstantHelpers.AGREEMENTFORMAT.STATES.ACCEPTED, searchValue);
            return Ok(result);
        }
    }
}
