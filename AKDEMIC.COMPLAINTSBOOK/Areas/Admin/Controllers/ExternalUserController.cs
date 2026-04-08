// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Management.Automation.Runspaces;
using System.Threading.Tasks;
using AKDEMIC.COMPLAINTSBOOK.Areas.Admin.ViewModels.ExternalUser;
using AKDEMIC.COMPLAINTSBOOK.Controllers;
using AKDEMIC.COMPLAINTSBOOK.Helpers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using IdentityServer4.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.COMPLAINTSBOOK.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.COMPUTER_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/usuarios-externos")]
    public class ExternalUserController : BaseController
    {
        private readonly IExternalUserService _externalUserService;
        private readonly IDataTablesService _dataTablesService;

        public ExternalUserController(
            IExternalUserService externalUserService,
            IDataTablesService dataTablesService
            )
        {
            _externalUserService = externalUserService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index()
            => View();


        [HttpGet("get-datatable")]
        public async Task<IActionResult> GetDatatable(string search, string startDate, string endDate)
        {
            var paremters = _dataTablesService.GetSentParameters();

            DateTime? startDateTime = null;
            DateTime? endDateTime = null;

            if (!string.IsNullOrEmpty(startDate))
                startDateTime = ConvertHelpers.DatepickerToUtcDateTime(startDate);

            if (!string.IsNullOrEmpty(endDate))
                endDateTime = ConvertHelpers.DatepickerToUtcDateTime(endDate);

            var result = await _externalUserService.GetExternalUsersDatatable(paremters, search, startDateTime, endDateTime);

            return Ok(result);
        }

        [HttpGet("agregar")]
        public IActionResult Add()
        {
            return View();
        }

        [HttpGet("editar/{id}")]
        public async Task<IActionResult> Edit(Guid id)
        {
            var externalUser = await _externalUserService.Get(id);

            var model = new ExternalUserViewModel();
            model.Name = externalUser.Name;
            model.PaternalSurname = externalUser.PaternalSurname;
            model.MaternalSurname = externalUser.MaternalSurname;
            model.DocumentNumber = externalUser.DocumentNumber;
            model.PhoneNumber = externalUser.PhoneNumber;
            model.Email = externalUser.Email;
            model.Id = externalUser.Id;

            return View(model);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(ExternalUserViewModel model)
        {
            if (await _externalUserService.AnyExternalUserByDni(model.DocumentNumber))
                return BadRequest($"El documento {model.DocumentNumber} ya se encuentra registrado.");

            var externalUser = new ExternalUser
            {
                Name = model.Name,
                PaternalSurname = model.PaternalSurname,
                MaternalSurname = model.MaternalSurname,
                FullName = $"{model.Name} {model.PaternalSurname} {model.MaternalSurname}",
                DocumentType = ConstantHelpers.DOCUMENT_TYPES.DNI,
                DocumentNumber = model.DocumentNumber,
                PhoneNumber = model.PhoneNumber,
                Email = model.Email,
            };

            await _externalUserService.Insert(externalUser);
            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(ExternalUserViewModel model)
        {
            var externalUser = await _externalUserService.Get(model.Id.Value);

            externalUser.Name = model.Name;
            externalUser.PaternalSurname = model.PaternalSurname;
            externalUser.MaternalSurname = model.MaternalSurname;
            externalUser.FullName = $"{model.Name} {model.PaternalSurname} {model.MaternalSurname}";
            externalUser.PhoneNumber = model.PhoneNumber;
            externalUser.Email = model.Email;

            await _externalUserService.Update(externalUser);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var externaluser = await _externalUserService.Get(id);
            await _externalUserService.Delete(externaluser);
            return Ok();
        }
    }
}
