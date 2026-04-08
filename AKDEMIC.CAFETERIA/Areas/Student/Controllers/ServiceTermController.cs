// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using AKDEMIC.CAFETERIA.Controllers;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Cafeteria;
using AKDEMIC.SERVICE.Services.Cafeteria.Interfaces;
using Microsoft.AspNetCore.Authorization;
using System.Threading.Tasks;
using System;
using Microsoft.AspNetCore.Mvc;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;
using AKDEMIC.CAFETERIA.Areas.Student.Models.ServiceTerm;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.ENTITIES.Models.Generals;
using Microsoft.AspNetCore.Identity;

namespace AKDEMIC.CAFETERIA.Areas.Student.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.STUDENTS)]
    [Area("Student")]
    [Route("estudiante/solicitudes-beca")]
    public class ServiceTermController : BaseController
    {

        private readonly IStudentService _studentService;
        private readonly IDataTablesService _dataTablesService;

        public ServiceTermController(IDataTablesService dataTablesService, 
            IStudentService studentService, UserManager<ApplicationUser> userManager) : base(userManager)
        {
           
            _studentService = studentService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index()
        {
            return View();
        }

        //[HttpGet("get")]
        //public async Task<IActionResult> GetTerms(string searchValue)
        //{
        //    var userId = _userManager.GetUserId(User);
        //    var student = _studentService.GetStudentByUser(userId);
        //    var sentParameters = _dataTablesService.GetSentParameters();
        //    var result = await _cafeteriaServiceTermService.GetCafeteriaServiceTermByStudentDatatable(sentParameters, student.Result.Id,searchValue);
        //    return Ok(result);
        //}

        //[HttpGet("get/{id}")]
        //public async Task<IActionResult> GetTerm(Guid id)
        //{
        //    var result = await _cafeteriaServiceTermService.GetCustom(id);

        //    return Ok(result);
        //}

        //[HttpPost("add/post/{id}")]
        //public async Task<IActionResult> AddPostulation(Guid id)
        //{
        //    var userId = _userManager.GetUserId(User);
        //    var student = _studentService.GetStudentByUser(userId);

        //    var postulation = new CafeteriaPostulation
        //    {
        //        Id = Guid.NewGuid(),
        //        CafeteriaServiceTermId = id,
        //        StudentId = student.Result.Id,
        //        Status = ConstantHelpers.CAFETERIA_POSTULATION.Pending,
        //    };

        //    await _cafeteriaPostulationService.Insert(postulation);
        //    return Ok();
        //}
    }
}
