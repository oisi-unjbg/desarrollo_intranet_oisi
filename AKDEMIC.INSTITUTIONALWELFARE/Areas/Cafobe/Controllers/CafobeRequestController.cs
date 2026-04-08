// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Options;
using AKDEMIC.CORE.Services;
using AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.ViewModels.CafobeRequestViewModels;
using AKDEMIC.INSTITUTIONALWELFARE.Controllers;
using AKDEMIC.SERVICE.Services.InstitutionalWelfare.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Microsoft.WindowsAzure.Storage.Auth;


namespace AKDEMIC.INSTITUTIONALWELFARE.Areas.Cafobe.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.CAFOBE)]
    [Area("Cafobe")]
    [Route("cafobe/apoyo-economico")]
    public class CafobeRequestController : BaseController
    {
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;
        private readonly ICafobeRequestService _cafobeRequestService;

        public CafobeRequestController(
            ICafobeRequestService cafobeRequestService,
            IOptions<CloudStorageCredentials> storageCredentials,
            IDataTablesService dataTablesService
        ) : base(dataTablesService)
        {
            _cafobeRequestService = cafobeRequestService;
            _storageCredentials = storageCredentials;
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

            var result = await _cafobeRequestService.GetAllDatatable(sentParameters, typeValue, statusValue, termId, careerId, searchValue);
            return Ok(result);
        }

        [HttpGet("{id}/tipo/requerimientos")]
        public async Task<IActionResult> GetRequestRequiremientsModal(Guid id)
        {
            var cafobeRequest = await _cafobeRequestService.GetDataById(id);
            cafobeRequest.SystemUrl = $"{HttpContext.Request.Scheme}://{HttpContext.Request.Host}";

            return PartialView("Partials/_CafobeRequestRequerimient", cafobeRequest);
        }

        [HttpPost("solicitud/cambiar-estado")]
        public async Task<IActionResult> CafobeRequestChangeStatus(CafobeRequestViewModel viewModel)
        {
            var cafobeRequest = await _cafobeRequestService.Get(viewModel.CafobeRequestId);

            var storage = new CloudStorageService(_storageCredentials);

            //Según el estado que se este cambiando se haran validaciones
            switch (viewModel.Status)
            {
                case ConstantHelpers.CAFOBE_REQUEST.STATUS.APPROVED:
                    //Solo puedes aprobar una solicitud , pendiente o subsanada
                    if (!(cafobeRequest.Status == ConstantHelpers.CAFOBE_REQUEST.STATUS.PENDING ||
                        cafobeRequest.Status == ConstantHelpers.CAFOBE_REQUEST.STATUS.CORRECTED))
                    {
                        return BadRequest("Solo se puede aprobar una solicitud pendiente o subsanada");
                    }

                    if (viewModel.ApprovedResolutionFile == null)
                        return BadRequest("Para aprobar una solicitud debe subir un resolución");

                    cafobeRequest.ApprovedResolutionUrl = await storage.UploadFile(viewModel.ApprovedResolutionFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.CAFOBEREQUEST_RESOLUTIONS,
                        Path.GetExtension(viewModel.ApprovedResolutionFile.FileName), ConstantHelpers.FileStorage.SystemFolder.INSTITUTIONALWELFARE);
                    cafobeRequest.SupportAmount = viewModel.SupportAmount;
                    break;
                case ConstantHelpers.CAFOBE_REQUEST.STATUS.DENIED:
                    if (!(cafobeRequest.Status == ConstantHelpers.CAFOBE_REQUEST.STATUS.PENDING ||
                        cafobeRequest.Status == ConstantHelpers.CAFOBE_REQUEST.STATUS.OBSERVED ||
                        cafobeRequest.Status == ConstantHelpers.CAFOBE_REQUEST.STATUS.CORRECTED))
                    {
                        return BadRequest("Solo se puede denegar una solicitud pendiente, observada o subsanada");
                    }
                    break;
                case ConstantHelpers.CAFOBE_REQUEST.STATUS.OBSERVED:
                    if (!(cafobeRequest.Status == ConstantHelpers.CAFOBE_REQUEST.STATUS.PENDING ||
                        cafobeRequest.Status == ConstantHelpers.CAFOBE_REQUEST.STATUS.CORRECTED))
                    {
                        return BadRequest("Solo se puede observar una solicitud pendiente o subsanada");
                    }
                    cafobeRequest.Observation = viewModel.Observation;
                    break;
                default:
                    return BadRequest("Solo puedes aprobar, denegar o observar solicitudes");
                    break;
            }

            cafobeRequest.Status = viewModel.Status;

            await _cafobeRequestService.Update(cafobeRequest);

            return Ok();
        }
    }
}
