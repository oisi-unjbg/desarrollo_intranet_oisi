// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.ViewModels.ExchangeRateViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ECONOMIC_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/tipo-cambio")]
    public class ExchangeRateController : BaseController
    {
        private readonly IExchangeRateService _exchangeRateService;

        public ExchangeRateController(IDataTablesService dataTablesService,
            IExchangeRateService exchangeRateService) : base(dataTablesService)
        {
            _exchangeRateService = exchangeRateService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {

            var sentParamters = _dataTablesService.GetSentParameters();
            var result = await _exchangeRateService.GetDatatable(sentParamters);

            return Ok(result);
        }

        [HttpPost("crear")]
        public async Task<IActionResult> Create(ExchangeRateViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Revise la información ingresada");

            //var isRepeated = await _serialNumberService.isRepeatedAsync(model.Series, model.DocumentType);
            //if (isRepeated) return BadRequest("El número de serie ya se encuentra asignado.");

            var date = ConvertHelpers.DatepickerToUtcDateTime(model.Date);

            var exchangeRate = new ExchangeRate
            {
                Date = date,
                SalePrice = model.SalePrice,
                PurchasePrice = model.PurchasePrice,
            };

            await _exchangeRateService.Insert(exchangeRate);
            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(ExchangeRateViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Revise la información ingresada");

            //var isRepeated = await _serialNumberService.isRepeatedAsync(model.Series, model.DocumentType);
            //if (isRepeated) return BadRequest("El número de serie ya se encuentra asignado.");

            var date = ConvertHelpers.DatepickerToUtcDateTime(model.Date);

            var exchangeRate = await _exchangeRateService.Get(model.Id);

            exchangeRate.Date = date;
            exchangeRate.SalePrice = model.SalePrice;
            exchangeRate.PurchasePrice = model.PurchasePrice;

            await _exchangeRateService.Update(exchangeRate);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _exchangeRateService.DeleteById(id);
            return Ok();
        }
    }
}
