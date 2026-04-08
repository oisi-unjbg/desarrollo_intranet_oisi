// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.StudentScaleViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/escalas-pago")]
    public class StudentScaleController : BaseController
    {
        private readonly IStudentScaleService _studentScaleService;

        public StudentScaleController(IDataTablesService dataTablesService,
            IStudentScaleService studentScaleService) : base(dataTablesService)
        {
            _studentScaleService = studentScaleService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentScaleService.GetDataDatatable(sentParameters, search);
            return Ok(result);
        }

        [HttpPost("crear")]
        public async Task<IActionResult> Create(StudentScaleViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Por favor, revise la información");

            var scale = new StudentScale
            {
                Name = model.Name,
            };

            await _studentScaleService.Insert(scale);
            return Ok();
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(StudentScaleViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Por favor, revise la información");

            var scale = await _studentScaleService.Get(model.Id);

            scale.Name = model.Name;

            await _studentScaleService.Update(scale);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _studentScaleService.DeleteById(id);
                return Ok();

            }
            catch (Exception)
            {
                return BadRequest("La escala tiene información relacionada");
            }
        }
    }
}
