using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.JOBEXCHANGE.Areas.Admin.ViewModels.AgreementFormatRequestViewModels;
using AKDEMIC.JOBEXCHANGE.Controllers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Areas.Admin.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.JOB_EXCHANGE_ADMIN + "," + ConstantHelpers.ROLES.DEAN + "," + ConstantHelpers.ROLES.DEAN_SECRETARY)]
    [Area("Admin")]
    [Route("admin/solicitudes-formato-convenio")]
    public class AgreementFormatRequestController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IAgreementFormatService _agreementFormatService;
        public AgreementFormatRequestController(
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager,
            IAgreementFormatService agreementFormatService
        ) : base(userManager)
        {
            _dataTablesService = dataTablesService;
            _agreementFormatService = agreementFormatService;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetNotAcceptedAgreementFormatDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _agreementFormatService.GetAllAgreementFormatNotAcceptedDatatable(sentParameters, searchValue);
            return Ok(result);
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> AgreementFormatDetail(Guid id)
        {
            var agreementFormat = await _agreementFormatService.GetById(id);
            return Ok(agreementFormat);
        }

        [HttpPost("observar-solicitud")]
        public async Task<IActionResult> AgreementFormatObserve(AgreementFormatRequestViewModel viewModel)
        {
            var agreementFormat = await _agreementFormatService.Get(viewModel.AgreementFormatId);
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            if (agreementFormat == null) return BadRequest("Sucedio un error");

            if (agreementFormat.State == ConstantHelpers.AGREEMENTFORMAT.STATES.ACCEPTED) return BadRequest("El formato de convenio ya fue aceptado");

            agreementFormat.State = ConstantHelpers.AGREEMENTFORMAT.STATES.OBSERVATED;
            agreementFormat.Observations = viewModel.Observation;

            await _agreementFormatService.SaveChanges();
            return Ok(agreementFormat);
        }

        [HttpPost("aprobar-solicitud")]
        public async Task<IActionResult> AgreementFormatApprove(Guid id)
        {
            var agreementFormat = await _agreementFormatService.Get(id);
            var user = await _userManager.GetUserAsync(User);

            if (agreementFormat == null || user == null) return BadRequest("Sucedio un error");

            if (agreementFormat.State == ConstantHelpers.AGREEMENTFORMAT.STATES.ACCEPTED) return BadRequest("El formato de convenio ya fue aceptado");

            agreementFormat.State = ConstantHelpers.AGREEMENTFORMAT.STATES.ACCEPTED;
            agreementFormat.ApprovedAt = DateTime.UtcNow;
            agreementFormat.ApprovedUserId = user.Id;

            await _agreementFormatService.SaveChanges();
            return Ok(agreementFormat);
        }
    }
}
