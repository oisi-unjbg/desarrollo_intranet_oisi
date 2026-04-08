// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.ViewModels.ProcedureFolderViewModels;
using AKDEMIC.DOCUMENTARYPROCEDURE.Controllers;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.DocumentaryProcedure.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.DOCUMENTARYPROCEDURE.Areas.Dependency.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.DEPENDENCY + "," +
        ConstantHelpers.ROLES.OFFICE
        )]
    [Area("Dependency")]
    [Route("dependencia/archivadores")]
    public class ProcedureFolderController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IProcedureFolderService _procedureFolderService;
        private readonly IDependencyService _dependencyService;
        private readonly AkdemicContext _context;
        private readonly IUserService _userService;

        public ProcedureFolderController(
            IDataTablesService dataTablesService,
            IProcedureFolderService procedureFolderService,
            IDependencyService dependencyService,
            AkdemicContext context,
            IUserService userService
            )
        {
            _dataTablesService = dataTablesService;
            _procedureFolderService = procedureFolderService;
            _dependencyService = dependencyService;
            _context = context;
            _userService = userService;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get-datatable")]
        public async Task<IActionResult> Get(string search)
        {
            var user = await _userService.GetUserByClaim(User);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var parameters = _dataTablesService.GetSentParameters();
            var dependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;

            var data = await _procedureFolderService.GetDatatable(parameters, Guid.Parse(dependencyId), search);
            return Ok(data);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(ProcedureFolderViewModel model)
        {
            var user = await _userService.GetUserByClaim(User);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var dependencyId = Guid.Parse(userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue);

            if (await _procedureFolderService.AnyByCode(model.Code, dependencyId))
                return BadRequest($"Ya existe un archivador con el código {model.Code}");

            var entity = new ProcedureFolder
            {
                Code = model.Code,
                Name = model.Name,
                DependencyId = dependencyId
            };

            await _procedureFolderService.Insert(entity);
            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(ProcedureFolderViewModel model)
        {
            var user = await _userService.GetUserByClaim(User);
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var dependencyId = Guid.Parse(userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue);

            if (await _procedureFolderService.AnyByCode(model.Code, dependencyId, model.Id))
                return BadRequest($"Ya existe un archivador con el código {model.Code}");

            var entity = await _procedureFolderService.Get(model.Id.Value);

            entity.Code = model.Code;
            entity.Name = model.Name;

            await _procedureFolderService.Update(entity);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _procedureFolderService.DeleteById(id);
            return Ok();
        }

        [HttpGet("{id}/tramites-asignados")]
        public async Task<IActionResult> Report(Guid id)
        {
            var entity = await _procedureFolderService.Get(id);
            ViewBag.Name = entity.Name;
            ViewBag.ProcedureFolderId = id;
            return View();
        }

        [HttpGet("{id}/tramites-asignados-datatable/get")]
        public async Task<IActionResult> ReportDatatable(Guid id)
        {
            var user = await _userService.GetUserByClaim(User);
            var parameters = _dataTablesService.GetSentParameters();
            var userClaimsDB = await _context.UserClaims.Where(x => x.UserId == user.Id).ToListAsync();

            var dependencyId = userClaimsDB.FirstOrDefault(x => x.ClaimType == ConstantHelpers.CLAIMS_USER.DEPENDENCY_ID).ClaimValue;
            var result = await _procedureFolderService.GetUserProceduresDatatable(parameters, id, Guid.Parse(dependencyId));
            return Ok(result);
        }
    }
}
