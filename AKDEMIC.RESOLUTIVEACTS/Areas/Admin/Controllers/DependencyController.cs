// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.DocumentaryProcedure;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.RESOLUTIVEACTS.Areas.Admin.ViewModels.Dependency;
using AKDEMIC.RESOLUTIVEACTS.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AKDEMIC.RESOLUTIVEACTS.Areas.Admin.Controllers
{
    [Authorize(Roles =
        ConstantHelpers.ROLES.SUPERADMIN
    )]
    [Area("Admin")]
    [Route("admin/dependencia")]
    public class DependencyController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly AkdemicContext _context;
        private readonly RoleManager<ApplicationRole> _roleManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public DependencyController(
            IDataTablesService dataTablesService,
            AkdemicContext context,
            RoleManager<ApplicationRole> roleManager,
            UserManager<ApplicationUser> userManager
            )
        {
            _dataTablesService = dataTablesService;
            _context = context;
            _roleManager = roleManager;
            _userManager = userManager;
        }

        public IActionResult Index()
            => View();

        [HttpGet("get-datatable")]
        public async Task<IActionResult> GetDatatable(string search)
        {
            var parameters = _dataTablesService.GetSentParameters();

            Expression<Func<Dependency, dynamic>> orderByPredicate = null;

            switch (parameters.OrderColumn)
            {
                case "0":
                    orderByPredicate = (x) => x.Name;
                    break;
                default:
                    orderByPredicate = (x) => x.Name;
                    break;
            }

            var query = _context.Dependencies.AsNoTracking();

            if (!string.IsNullOrEmpty(search))
                query = query.Where(x => x.Name.ToUpper().Contains(search.ToUpper()));

            var recordsTotal = await query.CountAsync();

            var data = await query
                .OrderByCondition(parameters.OrderDirection, orderByPredicate)
                .Skip(parameters.PagingFirstRecord)
                .Take(parameters.RecordsPerDraw)
                .Select(x => new
                {
                    x.Id,
                    x.Name,
                    x.Acronym,
                    x.EnabledResolutiveActs,
                    legalSecretary = x.LegalSecretary.FullName,
                    x.LegalSecretaryId,
                    x.ResolutiveActsDirectorId,
                    x.ResolutiveActsValidatorId,
                    resolutiveActsValidator = x.ResolutiveActsValidator.FullName,
                    resolutiveActsDirector = x.ResolutiveActsDirector.FullName
                })
                .ToListAsync();

            return Ok(new DataTablesStructs.ReturnedData<object>
            {
                Data = data,
                DrawCounter = parameters.DrawCounter,
                RecordsFiltered = recordsTotal,
                RecordsTotal = recordsTotal
            });
        }

        [HttpPost("asignar-roles")]
        public async Task<IActionResult> AssignRoles(DependencyViewModel model)
        {
            if (!await _roleManager.RoleExistsAsync(ConstantHelpers.ROLES.LEGAL_SECREATARY))
                await _roleManager.CreateAsync(new ApplicationRole { Name = ConstantHelpers.ROLES.LEGAL_SECREATARY });

            if (!await _roleManager.RoleExistsAsync(ConstantHelpers.ROLES.RESOLUTIVE_ACTS_DIRECTOR))
                await _roleManager.CreateAsync(new ApplicationRole { Name = ConstantHelpers.ROLES.RESOLUTIVE_ACTS_DIRECTOR });

            if (!await _roleManager.RoleExistsAsync(ConstantHelpers.ROLES.RESOLUTIVE_ACTS_VALIDATOR))
                await _roleManager.CreateAsync(new ApplicationRole { Name = ConstantHelpers.ROLES.RESOLUTIVE_ACTS_VALIDATOR });

            var dependency = await _context.Dependencies.Where(x => x.Id == model.Id).FirstOrDefaultAsync();

            if (!string.IsNullOrEmpty(dependency.LegalSecretaryId))
            {
                var previousLegalSecreatary = await _context.Users.Where(x => x.Id == dependency.LegalSecretaryId).FirstOrDefaultAsync();
                var dependenciesAssigned = await _context.Dependencies.Where(x => x.LegalSecretaryId == previousLegalSecreatary.Id).ToListAsync();
                if (dependenciesAssigned.Count() == 1)
                {
                    await _userManager.RemoveFromRoleAsync(previousLegalSecreatary, ConstantHelpers.ROLES.LEGAL_SECREATARY);
                }
            }

            if (!string.IsNullOrEmpty(dependency.ResolutiveActsDirectorId))
            {
                var previousResolutiveActsDirector = await _context.Users.Where(x => x.Id == dependency.ResolutiveActsDirectorId).FirstOrDefaultAsync();
                var dependenciesAssigned = await _context.Dependencies.Where(x => x.ResolutiveActsDirectorId == model.ResolutiveActsDirectorId).ToListAsync();
                if (dependenciesAssigned.Count() == 1)
                {
                    await _userManager.RemoveFromRoleAsync(previousResolutiveActsDirector, ConstantHelpers.ROLES.RESOLUTIVE_ACTS_DIRECTOR);
                }
            }

            if (!string.IsNullOrEmpty(dependency.ResolutiveActsValidatorId))
            {
                var previousResolutiveActValidtor = await _context.Users.Where(x => x.Id == dependency.ResolutiveActsValidatorId).FirstOrDefaultAsync();
                var dependenciesAssigned = await _context.Dependencies.Where(x => x.ResolutiveActsValidatorId == model.ResolutiveActsValidatorId).ToListAsync();
                if (dependenciesAssigned.Count() == 1)
                {
                    await _userManager.RemoveFromRoleAsync(previousResolutiveActValidtor, ConstantHelpers.ROLES.RESOLUTIVE_ACTS_VALIDATOR);
                }
            }

            var newLegalSecreatary = await _context.Users.Where(x => x.Id == model.LegalSecretaryId).FirstOrDefaultAsync();
            var newResolutiveActsDirector = await _context.Users.Where(x => x.Id == model.ResolutiveActsDirectorId).FirstOrDefaultAsync();
            var newResolutiveActValidator = await _context.Users.Where(x => x.Id == model.ResolutiveActsValidatorId).FirstOrDefaultAsync();

            dependency.LegalSecretaryId = model.LegalSecretaryId;
            dependency.ResolutiveActsDirectorId = model.ResolutiveActsDirectorId;
            dependency.ResolutiveActsValidatorId = model.ResolutiveActsValidatorId;

            if (newLegalSecreatary != null)
                await _userManager.AddToRoleAsync(newLegalSecreatary, ConstantHelpers.ROLES.LEGAL_SECREATARY);

            if (newResolutiveActsDirector != null)
                await _userManager.AddToRoleAsync(newResolutiveActsDirector, ConstantHelpers.ROLES.RESOLUTIVE_ACTS_DIRECTOR);

            if (newResolutiveActValidator != null)
                await _userManager.AddToRoleAsync(newResolutiveActValidator, ConstantHelpers.ROLES.RESOLUTIVE_ACTS_VALIDATOR);

            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost("habilitar")]
        public async Task<IActionResult> EnableResolutiveActs(Guid dependenciId)
        {
            var dependency = await _context.Dependencies.Where(x => x.Id == dependenciId).FirstOrDefaultAsync();
            dependency.EnabledResolutiveActs = !dependency.EnabledResolutiveActs;
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
