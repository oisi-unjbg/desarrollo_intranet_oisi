// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System.Threading.Tasks;
using System;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.SpecialEnrollmentFeeDetailViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using AKDEMIC.CORE.Services;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.ConfigurationViewModels;
using System.Linq;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.WindowsAzure.Storage.Auth;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;
using Microsoft.Extensions.Options;
using AKDEMIC.CORE.Options;
using System.IO;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.ENTITIES.Models.Laurassia;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    public class RoleManualController : BaseController
    {
        private readonly IRoleManualService _roleManualService;
        private readonly IRoleService _roleService;
        private readonly IOptions<CloudStorageCredentials> _storageCredentials;

        public RoleManualController(IDataTablesService dataTablesService,
            IRoleManualService roleManualService,
            IRoleService roleService,
            IOptions<CloudStorageCredentials> storageCredentials) : base(dataTablesService)
        {
            _roleManualService = roleManualService;
            _storageCredentials = storageCredentials;
            _roleService = roleService;
        }

        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _roleManualService.GetDataDatatable(sentParameters, ConstantHelpers.Solution.Enrollment, search);
            return Ok(result);
        }

        [HttpPost("crear")]
        public async Task<IActionResult> Insert(RoleManualViewModel model)
        {
            var manuals = await _roleManualService.GetAllBySolution(ConstantHelpers.Solution.Enrollment);
            if (manuals.Any(x => x.RoleId == model.RoleId))
                return BadRequest("Ya existe un manual para el rol seleccionado");

            var manual = new RoleManual
            {
                RoleId = model.RoleId,
                Solution = ConstantHelpers.Solution.Enrollment,
            };

            var role = await _roleService.Get(model.RoleId);
            var fileName = $"{ConstantHelpers.Solution.Values[ConstantHelpers.Solution.Enrollment]} - {role.Name}".RemoveAccents();
            var storage = new CloudStorageService(_storageCredentials);
            manual.FileUrl = await storage.UploadFile(model.ManualFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.SOLUTION_MANUALS,
                fileName, Path.GetExtension(model.ManualFile.FileName), null);

            await _roleManualService.Insert(manual);
            return Ok();
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(RoleManualViewModel model)
        {
            var manuals = await _roleManualService.GetAllBySolution(ConstantHelpers.Solution.Enrollment);
            if (manuals.Any(x => x.Id != model.Id && x.RoleId == model.RoleId))
                return BadRequest("Ya existe un manual para el rol seleccionado");

            var manual = await _roleManualService.Get(model.Id);
            manual.RoleId = model.RoleId;

            if (model.ManualFile != null)
            {
                var storage = new CloudStorageService(_storageCredentials);
                await storage.TryDelete(manual.FileUrl, ConstantHelpers.CONTAINER_NAMES.SOLUTION_MANUALS);

                var role = await _roleService.Get(model.RoleId);
                var fileName = $"{ConstantHelpers.Solution.Values[ConstantHelpers.Solution.Enrollment]} - {role.Name}".RemoveAccents();

                manual.FileUrl = await storage.UploadFile(model.ManualFile.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.SOLUTION_MANUALS,
                    fileName, Path.GetExtension(model.ManualFile.FileName), null);
            }

            await _roleManualService.Update(manual);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var manual = await _roleManualService.Get(id);
            var storage = new CloudStorageService(_storageCredentials);
            await storage.TryDelete(manual.FileUrl, ConstantHelpers.CONTAINER_NAMES.SOLUTION_MANUALS);
            await _roleManualService.DeleteById(id);
            return Ok();
        }
    }
}
