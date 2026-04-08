// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ADMISSION.Areas.Admission.Controllers
{
    [Area("Admission")]
    [Route("admision/constancia-admitidos")]
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.SUPERADMIN + "," + CORE.Helpers.ConstantHelpers.ROLES.ADMISSION_PRINCIPAL_OFFICE)]
    public class AdmittedCertificateDeliveryController : BaseController
    {
        private readonly IPostulantService _postulantService;
        public AdmittedCertificateDeliveryController(
            IPostulantService postulantService,
            IDataTablesService dataTablesService
        ) : base(dataTablesService)
        {
            _postulantService = postulantService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetStudents(Guid? applicationTermId = null, int proofOfIncomeStatus = -1,string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            int? proofOfIncomeStatusSearch = null;
            if (proofOfIncomeStatus != -1)
                proofOfIncomeStatusSearch = proofOfIncomeStatus;

            var result = await _postulantService.GetPostulantAdmittedDatatable(sentParameters, applicationTermId, proofOfIncomeStatusSearch, searchValue);

            return Ok(result);
        }

        [HttpPost("{postulantId}/entregar")]
        public async Task<IActionResult> AA(Guid postulantId)
        {
            var postulant = await _postulantService.Get(postulantId);
            if (postulant == null)
                return BadRequest("Sucedio un error");

            if (postulant.ProofOfIncomeStatus == ConstantHelpers.PROOF_OF_INCOME_STATUS.PICKED_UP)
                return BadRequest("Esta constancia de postulación ya fue entregada");

            if (postulant.ProofOfIncomeStatus != ConstantHelpers.PROOF_OF_INCOME_STATUS.GENERATED)
                return BadRequest("Solo se puede entregar constancias que tienen el estado de generada");

            postulant.ProofOfIncomeStatus = ConstantHelpers.PROOF_OF_INCOME_STATUS.PICKED_UP;
            await _postulantService.UpdatePostulant(postulant);
            return Ok();
        }
    }
}
