// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.JobExchange;
using AKDEMIC.ESCALAFON.Areas.Admin.ViewModels.LanguageViewModels;
using AKDEMIC.ESCALAFON.Controllers;
using AKDEMIC.SERVICE.Services.JobExchange.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ESCALAFON.Areas.Admin.Controllers
{
    [Authorize(Roles = SuperAdminOrEscalafonAdmin)]
    [Area("Admin")]
    [Route("admin/idiomas")]
    public class LanguageController : BaseController
    {
        private readonly ILanguageService _languageService;
        public LanguageController(
            IDataTablesService dataTablesService,
            ILanguageService languageService
        ) : base(dataTablesService)
        {
            _languageService = languageService;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _languageService.GetLanguageDatatable(sentParameters, searchValue);
            return Ok(result);
        }


        [HttpPost("agregar")]
        public async Task<IActionResult> Add(LanguageViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimName = viewModel.Name.Trim();

            if (await _languageService.AnyByName(trimName)) return BadRequest("Ya existe un idioma con este nombre");

            var language = new Language
            {
                Name = trimName,
            };

            await _languageService.Insert(language);

            return Ok();
        }


        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var language = await _languageService.Get(id);

            if (language == null) return BadRequest();

            var result = new
            {
                language.Id,
                language.Name
            };

            return Ok(result);
        }


        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(LanguageEditViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            string trimName = viewModel.Name.Trim();

            if (await _languageService.AnyByName(trimName, viewModel.Id)) return BadRequest("Ya existe un idioma con este nombre");

            var language = await _languageService.Get(viewModel.Id);

            language.Name = trimName;

            await _languageService.Update(language);

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var language = await _languageService.Get(id);
            if (language == null) return BadRequest("No se encontró el idioma");

            await _languageService.Delete(language);
            return Ok();
        }
    }
}
