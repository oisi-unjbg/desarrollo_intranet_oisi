// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.JOBEXCHANGE.ViewModels.UserSuggestionViewModels;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.JOBEXCHANGE.Controllers
{
    [Authorize]
    [Route("sugerencias")]
    public class UserSuggestionController : BaseController
    {
        private readonly IUserSuggestionService _userSuggestionService;
        private readonly IDataTablesService _dataTablesService;

        public UserSuggestionController(
            IUserSuggestionService userSuggestionService,
            IDataTablesService dataTablesService,
            UserManager<ApplicationUser> userManager
        ) : base(userManager)
        {
            _userSuggestionService = userSuggestionService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet("datatable/get")]
        public async Task<IActionResult> GetDatatable(string searchValue = null)
        {
            var user = await _userManager.GetUserAsync(User);
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _userSuggestionService.GetAllUserSuggestionDatatable(sentParameters, user.Id, searchValue);
            return Ok(result);
        }


        [HttpPost("agregar")]
        public async Task<IActionResult> Add(UserSuggestionViewModel viewModel)
        {
            var user = await _userManager.GetUserAsync(User);

            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var userSuggestion = new UserSuggestion
            {
                Title = viewModel.Title,
                Description = viewModel.Description,
                UserId = user.Id
            };

            await _userSuggestionService.Insert(userSuggestion);

            return Ok();
        }

        [HttpGet("{id}/detalle")]
        public async Task<IActionResult> Get(Guid id)
        {
            var userSuggestion = await _userSuggestionService.Get(id);

            if (userSuggestion == null) return BadRequest();

            var result = new
            {
                userSuggestion.Id,
                userSuggestion.Title,
                userSuggestion.Description
            };

            return Ok(result);
        }


        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(UserSuggestionEditViewModel viewModel)
        {
            if (!ModelState.IsValid) return BadRequest("Sucedio un error");

            var userSuggestion = await _userSuggestionService.Get(viewModel.Id);

            userSuggestion.Title = viewModel.Title;
            userSuggestion.Description = viewModel.Description;

            await _userSuggestionService.Update(userSuggestion);

            return Ok();
        }


        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var userSuggestion = await _userSuggestionService.Get(id);
            if (userSuggestion == null) return BadRequest("No se encontró la sugerencia");

            await _userSuggestionService.Delete(userSuggestion);
            return Ok();
        }
    }
}
