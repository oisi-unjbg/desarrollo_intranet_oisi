// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AKDEMIC.ENTITIES.Models.Generals;
using AKDEMIC.SERVICE.Services.Scale.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.TUTORING.Controllers.Api
{
    [Route("api/departamento-academico")]
    [Authorize]
    public class AcademicDepartmentController : Controller
    {
        private readonly IAcademicDepartmentService _academicDepartmentService;
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AcademicDepartmentController(
            SignInManager<ApplicationUser> signInManager,
            IAcademicDepartmentService academicDepartmentService
        )
        {
            _academicDepartmentService = academicDepartmentService;
            _signInManager = signInManager;
        }

        /// <summary>
        /// Obtiene una lista de las escuelas profesionales
        /// </summary>
        /// <returns>Retorna una lista en formato de select</returns>
        [HttpGet("get")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _academicDepartmentService.GetAcademicDepartmentSelect2ClientSide(User, null);
            return Ok(new { items = result });
        }
    }
}
