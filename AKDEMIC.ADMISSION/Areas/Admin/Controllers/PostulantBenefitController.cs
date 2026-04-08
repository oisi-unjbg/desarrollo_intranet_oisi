// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.PostulantBenefitViewModels;
using AKDEMIC.ADMISSION.Areas.Admin.ViewModels.SchoolViewModels;
using AKDEMIC.ADMISSION.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Admission;
using AKDEMIC.SERVICE.Services.Admission.Implementations;
using AKDEMIC.SERVICE.Services.Admission.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.ADMISSION.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.ADMISSION_ADMIN)]
    [Area("Admin")]
    [Route("admin/beneficios-postulantes")]
    public class PostulantBenefitController : BaseController
    {
        private readonly IPostulantBenefitService _postulantBenefitService;
        public PostulantBenefitController(IDataTablesService dataTablesService,
            IPostulantBenefitService postulantBenefitService) : base(dataTablesService)
        {
            _postulantBenefitService = postulantBenefitService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> GetDatatable(string search = null)
        {
            var sentParameters = _dataTablesService.GetSentParameters();
            var result = await _postulantBenefitService.GetDatatable(sentParameters, search);
            return Ok(result);
        }

        [HttpPost("registrar")]
        public async Task<IActionResult> Insert(PostulantBenefitViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Verifique la información ingresada");

            var currentBenefit = await _postulantBenefitService.GetByDocument(model.Document);
            if (currentBenefit != null) return BadRequest($"Ya existe un registro del documento {model.Document}");

            var postulantBenefit = new PostulantBenefit
            {
                Document = model.Document,
                Name = model.Name,
                MaternalSurname = model.MaternalSurname,
                PaternalSurname = model.PaternalSurname,
                ParentUserId = model.ParentUserId,
                ApplicationTermId = model.ApplicationTermId
            };
            await _postulantBenefitService.Insert(postulantBenefit);

            return Ok();
        }

        [HttpPost("actualizar")]
        public async Task<IActionResult> Update(PostulantBenefitViewModel model)
        {
            if (!ModelState.IsValid) return BadRequest("Verifique la información ingresada");

            var postulantBenefit = await _postulantBenefitService.Get(model.Id);
            if (postulantBenefit == null) return BadRequest("Verifique la información ingresada");

            //postulantBenefit.Document = model.Document;
            postulantBenefit.Name = model.Name;
            postulantBenefit.PaternalSurname = model.PaternalSurname;
            postulantBenefit.MaternalSurname = model.MaternalSurname;

            postulantBenefit.ApplicationTermId = model.ApplicationTermId;
            postulantBenefit.ParentUserId = model.ParentUserId;

            await _postulantBenefitService.Update(postulantBenefit);

            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _postulantBenefitService.DeleteById(id);
            return Ok();
        }
    }
}
