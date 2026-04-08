// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.External.ViewModels.UserProcedureHistoryViewModels;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using AKDEMIC.CORE.Extensions;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.External.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.EXTERNAL_USER)]
    [Area("External")]
    [Route("externo/historial-tramites")]
    public class UserProcedureHistoryController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IUserService _userService;
        private readonly IUserProcedureService _userProcedureService;
        private readonly IProcedureService _procedureService;
        private readonly IPaymentService _paymentService;
        private readonly IUserProcedureFileService _userProcedureFileService;

        public UserProcedureHistoryController(
            IDataTablesService dataTablesService,
            IUserService userService,
            IUserProcedureService userProcedureService,
            IProcedureService procedureService,
            IPaymentService paymentService,
            IUserProcedureFileService userProcedureFileService
            )
        {
            _dataTablesService = dataTablesService;
            _userService = userService;
            _userProcedureService = userProcedureService;
            _procedureService = procedureService;
            _paymentService = paymentService;
            _userProcedureFileService = userProcedureFileService;
        }


        public IActionResult Index()
           => View();

        [HttpGet("get")]
        public async Task<IActionResult> GetProcedureHistoryDatatable()
        {
            var user = await _userService.GetUserByClaim(User);
            var parameters = _dataTablesService.GetSentParameters();
            parameters.OrderDirection = "DESC";
            var result = await _userProcedureService.GetUserProcedureDatatable(parameters, user.Id);
            return Ok(result);
        }

        [HttpGet("{id}/detalle-solicitud")]
        public async Task<IActionResult> UserProcedureDetail(Guid id)
        {
            var userProcedure = await _userProcedureService.Get(id);
            var procedure = await _procedureService.Get(userProcedure.ProcedureId);

            var model = new UserProcedureViewModel
            {
                CreatedFormattedDate = userProcedure.CreatedAt.ToLocalDateTimeFormat(),
                Id = userProcedure.Id,
                ProcedureId = userProcedure.ProcedureId,
                ProcedureDuration = procedure.Duration,
                ProcedureName = procedure.Name,
                Status = userProcedure.Status,
                UrlImage = userProcedure.UrlImage,
                Comment = userProcedure.Comment
            };

            if (userProcedure.PaymentId.HasValue)
            {
                var payment = await _paymentService.Get(userProcedure.PaymentId.Value);
                model.Payment = new PaymentViewModel
                {
                    Discount = payment.Discount,
                    Id = payment.Id,
                    IgvAmount = payment.IgvAmount,
                    Quantity = payment.Quantity,
                    Status = payment.Status,
                    SubTotal = payment.SubTotal,
                    Total = payment.Total
                };
            }


            return View(model);
        }

        [HttpGet("{id}/detalle-solicitud/archivos-adjuntos")]
        public async Task<IActionResult> GetUserProcedureFileDatatable(Guid id)
        {
            var paremeters = _dataTablesService.GetSentParameters();
            var result = await _userProcedureService.GetRequerimentProcedure(paremeters, id);
            return Ok(result);
        }
    }
}
