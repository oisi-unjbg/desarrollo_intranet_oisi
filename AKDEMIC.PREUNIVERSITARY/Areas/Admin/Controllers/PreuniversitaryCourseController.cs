using System;
using System.Threading.Tasks;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Preuniversitary;
using AKDEMIC.PREUNIVERSITARY.Areas.Admin.ViewModels.PreuniversitaryCourseViewModels;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.PREUNIVERSITARY.Helpers;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.PREUNIVERSITARY_ADMIN)]
    [Area("Admin")]
    [Route("admin/cursos")]
    public class PreuniversitaryCourseController : BaseController
    {
        private readonly IPreuniversitaryCourseService _preuniversitaryCourseService;
        private readonly IDataTablesService _dataTablesService;

        public PreuniversitaryCourseController(
            IPreuniversitaryCourseService preuniversitaryCourseService,
            IDataTablesService dataTablesService
            ) 
        {
            _preuniversitaryCourseService = preuniversitaryCourseService;
            _dataTablesService = dataTablesService;
        }

        public IActionResult Index() => View();

        [HttpGet("get")]
        public async Task<IActionResult> Get(string searchValue)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryCourseService.GetCoursesDatatable(parameters, searchValue);
            return Ok(result);
        }

        [HttpGet("{id}/get")]
        public async Task<IActionResult> Get(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"Curso con '{id}' no encontrado.");
            var data = await _preuniversitaryCourseService.Get(id);
            var result = new PreuniversitaryCourseViewModel
            {
                Id = data.Id,
                Code = data.Code,
                Name = data.Name,
                CareerId = data.CareerId
            };
            return Ok(result);
        }

        [HttpPost("crear/post")]
        public async Task<IActionResult> Create([Bind(Prefix = "Add")]PreuniversitaryCourseViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if(await _preuniversitaryCourseService.AnyByCode(model.Code))
                return BadRequest($"Código de curso {model.Code} repetido.");

            var course = new PreuniversitaryCourse
            {
                Code = model.Code,
                Name = model.Name,
                CareerId = model.CareerId
            };

            await _preuniversitaryCourseService.Insert(course);
            return Ok();
        }

        [HttpPost("{id}/editar/post")]
        public async Task<IActionResult> Update(Guid id, [Bind(Prefix = "Edit")]PreuniversitaryCourseViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            if (id == Guid.Empty)
                return BadRequest($"Id de curso '{id}' no encontrado.");
            var course = await _preuniversitaryCourseService.Get(id);
            if(await _preuniversitaryCourseService.AnyByCode(model.Code,id))
                return BadRequest($"Código de curso {model.Code} repetido.");
            course.Code = model.Code;
            course.Name = model.Name;
            course.CareerId = model.CareerId;
            await _preuniversitaryCourseService.Update(course);
            return Ok();
        }

        [HttpPost("eliminar/post")]
        public async Task<IActionResult> Delete(Guid id)
        {
            if (id == Guid.Empty)
                return BadRequest($"Id de curso '{id}' no encontrado.");
            var course = await _preuniversitaryCourseService.Get(id);
            await _preuniversitaryCourseService.Delete(course);
            return Ok();
        }
    }
}