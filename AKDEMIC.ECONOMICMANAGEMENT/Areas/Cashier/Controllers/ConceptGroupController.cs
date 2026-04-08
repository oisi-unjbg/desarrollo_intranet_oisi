// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.ViewModels.ConceptGroupViewModels;
using AKDEMIC.ECONOMICMANAGEMENT.Controllers;
using AKDEMIC.ENTITIES.Models.EconomicManagement;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.EconomicManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ECONOMICMANAGEMENT.Areas.Cashier.Controllers
{
    [Authorize(Roles = CORE.Helpers.ConstantHelpers.ROLES.CASHIER)]
    [Area("Cashier")]
    [Route("cajero/grupos-conceptos")]
    public class ConceptGroupController : BaseController
    {
        private readonly IConceptGroupService _conceptGroupService;
        private readonly IConceptGroupDetailService _conceptGroupDetailService;
        public ConceptGroupController(UserManager<ApplicationUser> userManager,
            IDataTablesService dataTablesService,
            IConceptGroupDetailService conceptGroupDetailService,
            IConceptGroupService conceptGroupService) : base(userManager, dataTablesService)
        {
            _conceptGroupService = conceptGroupService;
            _conceptGroupDetailService = conceptGroupDetailService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _conceptGroupService.GetConceptGroupsDatatable(sentParameters, User, search);
            return Ok(result);
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Create(ConceptGroupViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var group = new ConceptGroup
            {
                Name = model.Name,
                UserId = _userManager.GetUserId(User)
            };

            await _conceptGroupService.Insert(group);
            return Ok();
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(ConceptGroupViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var group = await _conceptGroupService.Get(model.Id);
            group.Name = model.Name;
            await _conceptGroupService.Update(group);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var details = await _conceptGroupDetailService.GetAllByGroupId(id);
            if (details.Any())
                await _conceptGroupDetailService.DeleteRange(details);

            await _conceptGroupService.DeleteById(id);
            return Ok();
        }

        [HttpGet("detalle/get")]
        public async Task<IActionResult> GetGroupDetails(Guid id)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _conceptGroupDetailService.GetGroupDetailsDatatable(sentParameters, id);
            return Ok(result);
        }

        [HttpPost("detalle/agregar")]
        public async Task<IActionResult> AddConcept(GroupDetailViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var detail = new ConceptGroupDetail
            {
                ConceptGroupId = model.GroupId,
                ConceptId = model.ConceptId
            };

            try
            {
                await _conceptGroupDetailService.Insert(detail);
                return Ok();
            }
            catch (Exception)
            {
                return BadRequest("El concepto ya esta en la agrupación");
            }

        }

        [HttpPost("detalle/eliminar")]
        public async Task<IActionResult> RemoveConcept(GroupDetailViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            var detail = await _conceptGroupDetailService.Get(model.GroupId, model.ConceptId);
            await _conceptGroupDetailService.Delete(detail);
            return Ok();
        }
    }
}
