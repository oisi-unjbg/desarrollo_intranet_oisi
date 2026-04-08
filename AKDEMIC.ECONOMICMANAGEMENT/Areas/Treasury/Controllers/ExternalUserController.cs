// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.ViewModels.ExternalUserViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Treasury.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.TREASURY)]
    [Area("Treasury")]
    [Route("tesoreria/usuarios-externos")]
    public class ExternalUserController : BaseController
    {
        private readonly IExternalUserService _externalUserService;

        public ExternalUserController(
            IDataTablesService dataTablesService,
            IExternalUserService externalUserService
        ) : base(dataTablesService)
        {
            _externalUserService = externalUserService;
        }

        public IActionResult Index() => View();

        /// <summary>
        /// Método para obtener el listado de usuarios externos para ser usado en tablas
        /// </summary>
        /// <param name="search">Texto de búsqueda</param>
        /// <returns>Listado de usuarios externos</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetExternalUsers(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _externalUserService.GetExternalUsersDatatable(sentParameters, search);
            return Ok(result);
        }

        /// <summary>
        /// Método para añadir un usuario externo
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos del usuario externo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("crear")]
        public async Task<IActionResult> Create(ExternalUserViewModel model)
        {
            if (await _externalUserService.IsDniDuplicated(model.DocumentNumber) && model.DocumentType == ConstantHelpers.DOCUMENT_TYPES.DNI)
                return BadRequest("El DNI ingresado ya existe");

            var externalUser = new ExternalUser
            {
                Name = model.Name,
                Email = model.Email,
                Address = model.Address,
                PhoneNumber = model.PhoneNumber,
                DocumentNumber = model.DocumentNumber,
                DocumentType = model.DocumentType,
                PaternalSurname = model.PaternalSurname,
                MaternalSurname = model.MaternalSurname,
            };

            if (model.DocumentType == ConstantHelpers.DOCUMENT_TYPES.RUC)
            {
                externalUser.BusinessName = model.Name;
                externalUser.FullName = model.Name;
            }
            else
            {
                externalUser.FullName = $"{(string.IsNullOrEmpty(model.PaternalSurname) ? "" : $"{model.PaternalSurname} ")}{(string.IsNullOrEmpty(model.MaternalSurname) ? "" : $"{model.MaternalSurname}")} {(string.IsNullOrEmpty(model.Name) ? "" : $"{model.Name}")}";
            }

            await _externalUserService.Insert(externalUser);

            var result = new
            {
                id = externalUser.Id,
                fullName = externalUser.FullName
            };

            return Ok(result);
        }

        /// <summary>
        /// Método para editar un usuario externo
        /// </summary>
        /// <param name="viewModel">Objeto que contiene los datos actualizados del usuario externo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("editar")]
        public async Task<IActionResult> Edit(ExternalUserViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest();

            if (await _externalUserService.IsDniDuplicated(model.DocumentNumber, model.Id) && model.DocumentType == ConstantHelpers.DOCUMENT_TYPES.DNI)
                return BadRequest("El DNI ingresado ya existe");

            var externalUser = await _externalUserService.Get(model.Id);
            if (externalUser == null) return BadRequest("No se encontro el usuario extenro");

            externalUser.Name = model.Name;
            externalUser.Email = model.Email;
            externalUser.Address = model.Address;
            externalUser.PhoneNumber = model.PhoneNumber;
            externalUser.DocumentNumber = model.DocumentNumber;
            externalUser.DocumentType = model.DocumentType;

            if (model.DocumentType == ConstantHelpers.DOCUMENT_TYPES.RUC)
            {
                externalUser.PaternalSurname = string.Empty;
                externalUser.MaternalSurname = string.Empty;
                externalUser.BusinessName = model.Name;
                externalUser.FullName = model.Name;
            }
            else
            {
                externalUser.PaternalSurname = model.PaternalSurname;
                externalUser.MaternalSurname = model.MaternalSurname;
                externalUser.BusinessName = string.Empty;
                externalUser.FullName = $"{(string.IsNullOrEmpty(model.PaternalSurname) ? "" : $"{model.PaternalSurname} ")}{(string.IsNullOrEmpty(model.MaternalSurname) ? "" : $"{model.MaternalSurname}")} {(string.IsNullOrEmpty(model.Name) ? "" : $"{model.Name}")}";
            }

            await _externalUserService.Update(externalUser);
            return Ok();
        }

        /// <summary>
        /// Método para eliminar un usuario externo
        /// </summary>
        /// <param name="id">Identificador del usuario externo</param>
        /// <returns>Código de estado HTTP</returns>
        [HttpPost("eliminar")]
        public async Task<IActionResult> DeleteExternalUser(Guid id)
        {
            var externalUser = await _externalUserService.Get(id);
            if (externalUser == null) return BadRequest("No se encontro el usuario extenro");

            var hasAnyUserExternalProcedure = await _externalUserService.HasAnyUserExternalProcedure(externalUser.Id);
            if (hasAnyUserExternalProcedure)
                return BadRequest("El usuario externo presenta información relacionada");

            await _externalUserService.Delete(externalUser);
            return Ok();
        }
    }
}
