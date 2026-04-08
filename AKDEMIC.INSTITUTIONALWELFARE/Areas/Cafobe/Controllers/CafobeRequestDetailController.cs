// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using AKDEMIC.CORE.Services;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.ViewModels.CafobeRequestViewModels;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Implementations;
using Microsoft.WindowsAzure.Storage.Auth;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.ViewModels.CafobeRequestDetailViewModels;

namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.CAFOBE)]
    [Area("Cafobe")]
    [Route("cafobe/rendicion-cuentas")]
    public class CafobeRequestDetailController : BaseController
    {
        private readonly ICafobeRequestDetailService _cafobeRequestDetailService;

        public CafobeRequestDetailController(
            ICafobeRequestDetailService cafobeRequestDetailService,
            IDataTablesService dataTablesService
        ) : base(dataTablesService)
        {
            _cafobeRequestDetailService = cafobeRequestDetailService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(int? type = -1, int? status = -1, Guid? termId = null, Guid? careerId = null, string searchValue = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            int? typeValue = null;
            int? statusValue = null;

            if (type != -1) typeValue = type;
            if (status != -1) statusValue = status;

            var result = await _cafobeRequestDetailService.GetAllDatatable(sentParameters, typeValue, statusValue, termId, careerId, searchValue);
            return Ok(result);
        }


        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> GetDetailModal(Guid id)
        {
            var cafobeRequestDetail = await _cafobeRequestDetailService.GetDataById(id);
            cafobeRequestDetail.SystemUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";

            return PartialView("Partials/_CafobeRequestDetail", cafobeRequestDetail);
        }

        [HttpPost("solicitud/cambiar-estado")]
        public async Task<IActionResult> CafobeRequestChangeStatus(CafobeRequestDetailViewModel viewModel)
        {
            var cafobeRequestDetail = await _cafobeRequestDetailService.Get(viewModel.CafobeRequestId);

            //Según el estado que se este cambiando se haran validaciones
            switch (viewModel.Status)
            {
                case ConstantHelpers.CAFOBE_REQUEST_DETAIL.STATUS.APPROVED:
                    //Solo puedes aprobar una solicitud , pendiente o subsanada
                    if (!(cafobeRequestDetail.Status == ConstantHelpers.CAFOBE_REQUEST_DETAIL.STATUS.PENDING ||
                        cafobeRequestDetail.Status == ConstantHelpers.CAFOBE_REQUEST_DETAIL.STATUS.CORRECTED))
                    {
                        return BadRequest("Solo se puede aprobar una solicitud pendiente o subsanada");
                    }

                    break;
                case ConstantHelpers.CAFOBE_REQUEST_DETAIL.STATUS.DENIED:
                    if (!(cafobeRequestDetail.Status == ConstantHelpers.CAFOBE_REQUEST_DETAIL.STATUS.PENDING ||
                        cafobeRequestDetail.Status == ConstantHelpers.CAFOBE_REQUEST_DETAIL.STATUS.OBSERVED ||
                        cafobeRequestDetail.Status == ConstantHelpers.CAFOBE_REQUEST_DETAIL.STATUS.CORRECTED))
                    {
                        return BadRequest("Solo se puede denegar una solicitud pendiente, observada o subsanada");
                    }
                    break;
                case ConstantHelpers.CAFOBE_REQUEST_DETAIL.STATUS.OBSERVED:
                    if (!(cafobeRequestDetail.Status == ConstantHelpers.CAFOBE_REQUEST_DETAIL.STATUS.PENDING ||
                        cafobeRequestDetail.Status == ConstantHelpers.CAFOBE_REQUEST_DETAIL.STATUS.CORRECTED))
                    {
                        return BadRequest("Solo se puede observar una solicitud pendiente o subsanada");
                    }
                    cafobeRequestDetail.Comentary = viewModel.Comentary;
                    break;
                default:
                    return BadRequest("Solo puedes aprobar, denegar o observar solicitudes");
                    break;
            }

            cafobeRequestDetail.Status = viewModel.Status;

            await _cafobeRequestDetailService.Update(cafobeRequestDetail);

            return Ok();
        }
    }
}
