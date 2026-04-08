// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.StudentBenefitViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/beneficios-estudiante")]
    public class StudentBenefitController : BaseController
    {
        private readonly IStudentBenefitService _studentBenefitService;
        public StudentBenefitController(IDataTablesService dataTablesService,
            IStudentBenefitService studentBenefitService) : base(dataTablesService)
        {
            _studentBenefitService = studentBenefitService;
        }
        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(string search)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _studentBenefitService.GetDataDatatable(sentParameters, search);
            return Ok(result);
        }

        [HttpPost("crear")]
        public async Task<IActionResult> Create(StudentBenefitViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest("Por favor, revise la información");

            var benefit = new StudentBenefit
            {
                Name = model.Name,
                Discount = model.Discount,
            };

            await _studentBenefitService.Insert(benefit);
            return Ok();
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(StudentBenefitViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Por favor, revise la información");

            var benefit = await _studentBenefitService.Get(model.Id);

            benefit.Name = model.Name;
            benefit.Discount = model.Discount;

            await _studentBenefitService.Update(benefit);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                await _studentBenefitService.DeleteById(id);
                return Ok();

            }
            catch (Exception)
            {
                return BadRequest("El beneficio tiene información relacionada");
            }
        }
    }
}
