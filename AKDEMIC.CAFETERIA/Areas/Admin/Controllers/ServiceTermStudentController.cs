// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CAFETERIA.Areas.Admin.Models.ServiceTermStudent;
using AKDEMIC.CAFETERIA.Controllers;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.REPOSITORY.Data;
using AKDEMIC.SERVICE.Services.Cafeteria.Implementations;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using DinkToPdf.Contracts;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.CAFETERIA.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.CAFETERIA_ADMIN)]
    [Area("Admin")]
    [Route("admin/tramite-beca-estudiante")]
    public class ServiceTermStudentController : BaseController
    {
        private readonly IDataTablesService _dataTablesService;
        private readonly IStudentService _studentService;
        public ServiceTermStudentController(
    IDataTablesService dataTablesService,
    IStudentService studentService
)
        {
            _dataTablesService = dataTablesService;
            _studentService = studentService;

        }

        //[HttpGet("solicitudes/{serviceTermid}")]
        //public async Task<IActionResult> Index(Guid serviceTermId)
        //{
        //    var serviceTerm = await _cafeteriaServiceTermService.FirstOrDefaultById(serviceTermId);

        //    var model = new ServiceTermStudentViewModel
        //    {
        //        Name = serviceTerm.Description,
        //        Begin = serviceTerm.DateBegin.ToLocalDateFormat(),
        //        End = serviceTerm.DateEnd.ToLocalDateFormat(),
        //        Id = serviceTerm.Id
        //    };

        //    return View(model);
        //}

        //[HttpGet("get/{serviceTermId}")]
        //public async Task<IActionResult> GetStudents(string searchValue,Guid serviceTermId)
        //{
        //    var sentParameters = _dataTablesService.GetSentParameters();
        //    var result = await
        //        _cafeteriaPostulationService.GetAllStudentsByIdDatatable(sentParameters, serviceTermId, searchValue);
        //    return Ok(result);
        //}

        //[HttpPost("cambiar-estado/{id}/{status}")]
        //public async Task<IActionResult> AddServiceTerm(Guid id, byte status)
        //{
        //    var previous = await _cafeteriaPostulationService.FirstOrDefaultById(id);

        //    previous.Status = status;

        //    if (status == ConstantHelpers.CAFETERIA_POSTULATION.Approved)
        //    {
        //        var userCafeteriaServiceTerm = new UserCafeteriaServiceTerm
        //        {
        //            StudentId = previous.StudentId,
        //            CafeteriaServiceTermId = previous.CafeteriaServiceTermId,
        //        };

        //        await _userCafeteriaServiceTermService.Insert(userCafeteriaServiceTerm);
        //    }

        //    await _cafeteriaPostulationService.Update(previous);
        //    return Ok();
        //}
    }
}
