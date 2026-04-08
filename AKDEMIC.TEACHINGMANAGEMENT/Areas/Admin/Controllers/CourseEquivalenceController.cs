// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.CORE.Structs;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using AKDEMIC.TEACHINGMANAGEMENT.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Graph;
using static AKDEMIC.CORE.Helpers.ConstantHelpers;

namespace AKDEMIC.TEACHINGMANAGEMENT.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.TEACHING_MANAGEMENT_ADMIN)]
    [Area("Admin")]
    [Route("admin/cursos-equivalentes")]
    public class CourseEquivalenceController : BaseController
    {
        private readonly ICareerCourseEquivalenceService _careerCourseEquivalenceService;
        private readonly IDataTablesService _dataTablesService;

        public CourseEquivalenceController(
            ICareerCourseEquivalenceService careerCourseEquivalenceService,
            IDataTablesService dataTablesService
            )
        {
            _careerCourseEquivalenceService = careerCourseEquivalenceService;
            _dataTablesService = dataTablesService;
        }


        public IActionResult Index()
            => View();

        [HttpGet("get-cursos-datatable")]
        public async Task<IActionResult> GetCoursesDataTable(Guid? careerId, Guid? curriculumId, string search)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _careerCourseEquivalenceService.GetCoursesDataTable(parameters, careerId, curriculumId, search);
            return Ok(result);
        }

        [HttpGet("get-cursos-equivalentes-datatable")]
        public async Task<IActionResult> GetCareerCourseEquivalenceDataTable(Guid courseId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _careerCourseEquivalenceService.GetCourseEquivalenceDataTable(parameters, courseId);
            return Ok(result);
        }

        [HttpPost("agregar-equivalencia")]
        public async Task<IActionResult> AddCareerCourseEquivalence(Guid courseId, Guid equivalenceCoureId)
        {
            if (await _careerCourseEquivalenceService.Exist(courseId, equivalenceCoureId))
                return BadRequest("El curso ya ha sido asignado.");

            var entity = new CareerCourseEquivalence
            {
                CourseId = courseId,
                EquivalenceCoureId = equivalenceCoureId
            };

            await _careerCourseEquivalenceService.Insert(entity);
            return Ok();
        }

        [HttpPost("eliminar-equivalencia")]
        public async Task<IActionResult> DeleteCareerCourseEquivalence(Guid id)
        {
            var entity = await _careerCourseEquivalenceService.Get(id);
            await _careerCourseEquivalenceService.Delete(entity);
            return Ok();
        }

        [HttpPost("generar-secciones")]
        public async Task<IActionResult> GenerateSections(Guid courseId)
        {
            var result = await _careerCourseEquivalenceService.GenerateSections(courseId);

            if (!result.Success)
                return BadRequest(result.Message);

            return Ok(result.Message);
        }

    }
}
