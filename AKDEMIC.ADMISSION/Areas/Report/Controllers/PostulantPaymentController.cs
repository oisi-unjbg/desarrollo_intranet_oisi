// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.ADMISSION.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ADMISSION.Areas.Report.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Report")]
    [Route("reporte/pago-postulante")]
    public class PostulantPaymentController : BaseController
    {
        private readonly IPostulantService _postulantService;

        public PostulantPaymentController(IDataTablesService dataTablesService,
            IPostulantService postulantService) : base(dataTablesService)
        {
            _postulantService = postulantService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(Guid applicationTermId, string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _postulantService.GetPostulantPaymentDatatable(sentParameters, applicationTermId, search);
            return Ok(result);
        }

    }
}
