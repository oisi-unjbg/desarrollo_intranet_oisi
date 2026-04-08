// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENROLLMENT.Areas.Admin.Models.SpecialEnrollmentFeeDetailViewModels;
using AKDEMIC.ENROLLMENT.Controllers;
using AKDEMIC.ENTITIES.Models.Enrollment;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.ENROLLMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ENROLLMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/cuotas-matricula-especial")]
    public class SpecialEnrollmentFeeDetailController : BaseController
    {
        private readonly ITermService _termService;
        private readonly ISpecialEnrollmentFeeDetailService _specialEnrollmentFeeDetailService;

        public SpecialEnrollmentFeeDetailController(IDataTablesService dataTablesService,
            ITermService termService,
            ISpecialEnrollmentFeeDetailService specialEnrollmentFeeDetailService) : base(dataTablesService)
        {
            _termService = termService;
            _specialEnrollmentFeeDetailService = specialEnrollmentFeeDetailService;
        }

        public IActionResult Index()
        {
            return View();
        }


        [HttpGet("get")]
        public async Task<IActionResult> Get()
        {
            var term = await _termService.GetActiveTerm();
            if (term == null)
                return BadRequest("No existe periodo activo");

            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _specialEnrollmentFeeDetailService.GetDataDatatable(sentParameters, term.Id);
            return Ok(result);
        }

        [HttpPost("crear")]
        public async Task<IActionResult> Insert(SpecialEnrollmentFeeDetailViewModel model)
        {
            var term = await _termService.GetActiveTerm();
            if (term == null)
                return BadRequest("No existe periodo activo");

            var details = await _specialEnrollmentFeeDetailService.GetAllByTerm(term.Id);
            if (details.Any(x => x.FeeNumber == model.FeeNumber
            && ((x.MinCredits <= model.MinCredits && model.MinCredits <= x.MaxCredits) || (x.MinCredits <= model.MaxCredits && model.MaxCredits <= x.MaxCredits))))
                return BadRequest($"Ya existe la cuota {model.FeeNumber} en el rango de créditos indicado");

            var feeDetail = new SpecialEnrollmentFeeDetail
            {
                FeeNumber = model.FeeNumber,
                DueDate = ConvertHelpers.DatepickerToUtcDateTime(model.DueDate),
                IssueDate = ConvertHelpers.DatepickerToUtcDateTime(model.IssueDate),
                MaxCredits = model.MaxCredits,
                MinCredits = model.MinCredits,
                TermId = term.Id
            };

            await _specialEnrollmentFeeDetailService.Insert(feeDetail);
            return Ok();
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(SpecialEnrollmentFeeDetailViewModel model)
        {
            var term = await _termService.GetActiveTerm();
            if (term == null)
                return BadRequest("No existe periodo activo");

            var details = await _specialEnrollmentFeeDetailService.GetAllByTerm(term.Id);
            if (details.Any(x => x.Id != model.Id && x.FeeNumber == model.FeeNumber
            && ((x.MinCredits <= model.MinCredits && model.MinCredits <= x.MaxCredits) || (x.MinCredits <= model.MaxCredits && model.MaxCredits <= x.MaxCredits))))
                return BadRequest($"Ya existe la cuota {model.FeeNumber} en el rango de créditos indicado");

            var feeDetail = await _specialEnrollmentFeeDetailService.Get(model.Id);

            feeDetail.FeeNumber = model.FeeNumber;
            feeDetail.DueDate = ConvertHelpers.DatepickerToUtcDateTime(model.DueDate);
            feeDetail.IssueDate = ConvertHelpers.DatepickerToUtcDateTime(model.IssueDate);
            feeDetail.MaxCredits = model.MaxCredits;
            feeDetail.MinCredits = model.MinCredits;

            await _specialEnrollmentFeeDetailService.Update(feeDetail);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var detail = await _specialEnrollmentFeeDetailService.Get(id);
            if (detail.WasGenerated)
                return BadRequest("La cuota ya fue generada");

            await _specialEnrollmentFeeDetailService.DeleteById(id);
            return Ok();
        }
    }
}
