// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.Preuniversitary;
using AKDEMIC.PREUNIVERSITARY.Areas.Admin.ViewModels.PreuniversitaryExamViewModels;
using AKDEMIC.PREUNIVERSITARY.Controllers;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.Preuniversitary.Interfaces;
using DocumentFormat.OpenXml.Office2010.ExcelAc;
using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AKDEMIC.PREUNIVERSITARY.Areas.Admin.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.SUPERADMIN + "," + ConstantHelpers.ROLES.PREUNIVERSITARY_ADMIN)]
    [Area("Admin")]
    [Route("admin/gestion-examanes")]
    public class PreuniversitaryExamController : BaseController
    {
        private readonly IPreuniversitaryExamService _preuniversitaryExamService;
        private readonly IDataTablesService _dataTablesService;
        private readonly IUserService _userService;
        private readonly IPreuniversitaryExamTeacherService _preuniversitaryExamTeacherService;
        private readonly IPreuniversitaryExamClassroomService _preuniversitaryExamClassroomService;
        private readonly IPreuniversitaryExamClassroomPostulantService _preuniversitaryExamClassroomPostulantService;

        public PreuniversitaryExamController(
            IPreuniversitaryExamService preuniversitaryExamService,
            IDataTablesService dataTablesService,
            IUserService userService,
            IPreuniversitaryExamTeacherService preuniversitaryExamTeacherService,
            IPreuniversitaryExamClassroomService preuniversitaryExamClassroomService,
            IPreuniversitaryExamClassroomPostulantService preuniversitaryExamClassroomPostulantService
            )
        {
            _preuniversitaryExamService = preuniversitaryExamService;
            _dataTablesService = dataTablesService;
            _userService = userService;
            _preuniversitaryExamTeacherService = preuniversitaryExamTeacherService;
            _preuniversitaryExamClassroomService = preuniversitaryExamClassroomService;
            _preuniversitaryExamClassroomPostulantService = preuniversitaryExamClassroomPostulantService;
        }

        public IActionResult Index()
            => View();

        #region Exams

        [HttpGet("get-datatable")]
        public async Task<IActionResult> GetDatatable(Guid? termId)
        {
            var paremeters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryExamService.GetDatatable(paremeters, termId);
            return Ok(result);
        }

        [HttpPost("agregar")]
        public async Task<IActionResult> Add(ExamViewModel model)
        {
            if (await _preuniversitaryExamService.AnyByCode(model.Code, model.PreuniversitaryTermId))
                return BadRequest("El código del examen ya se encuentra registrado.");

            var entity = new PreuniversitaryExam
            {
                Code = model.Code,
                Name = model.Name,
                MinimumScore = model.MinimumScore,
                Weight = model.Weight,
                DateEvaluation = ConvertHelpers.DatepickerToUtcDateTime(model.DateEvaluation),
                PreuniversitaryTermId = model.PreuniversitaryTermId
            };

            await _preuniversitaryExamService.Insert(entity);
            return Ok();
        }

        [HttpPost("editar")]
        public async Task<IActionResult> Edit(ExamViewModel model)
        {
            if (await _preuniversitaryExamService.AnyByCode(model.Code, model.PreuniversitaryTermId, model.Id))
                return BadRequest("El código del examen ya se encuentra registrado.");

            var entity = await _preuniversitaryExamService.Get(model.Id.Value);

            entity.Code = model.Code;
            entity.Name = model.Name;
            entity.MinimumScore = model.MinimumScore;
            entity.Weight = model.Weight;
            entity.DateEvaluation = ConvertHelpers.DatepickerToUtcDateTime(model.DateEvaluation);
            entity.PreuniversitaryTermId = model.PreuniversitaryTermId;

            await _preuniversitaryExamService.Update(entity);
            return Ok();
        }

        [HttpPost("eliminar")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var entity = await _preuniversitaryExamService.Get(id);
                await _preuniversitaryExamService.Delete(entity);
                return Ok();
            }
            catch (Exception)
            {
                return BadRequest("Existe información relacionada.");
            }
        }

        #endregion


        [HttpGet("{preuniversitaryExamId}/asignacion")]
        public async Task<IActionResult> Assignment(Guid preuniversitaryExamId)
        {
            var exam = await _preuniversitaryExamService.Get(preuniversitaryExamId);
            var model = new ExamViewModel
            {
                Id = exam.Id,
                Code = exam.Code,
                Name = exam.Name
            };

            return View(model);
        }

        #region Classroom

        [HttpGet("aulas/get-datatable")]
        public async Task<IActionResult> GetClassroomDatatable(Guid preuniversitaryExamId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryExamClassroomService.GetDatatable(parameters, preuniversitaryExamId);
            return Ok(result);
        }

        [HttpPost("aulas/agregar")]
        public async Task<IActionResult> AddClassroom(ClassroomViewModel model)
        {
            if(await _preuniversitaryExamClassroomService.AnyClassroomByExam(model.ClassroomId, model.PreuniversitaryExamId, model.Id))
                return BadRequest("El aula ya se encuentra asignada al examen.");

            var entity = new PreuniversitaryExamClassroom
            {
                ClassroomId = model.ClassroomId,
                Vacancies = model.Vacancies,
                PreuniversitaryExamId = model.PreuniversitaryExamId,
            };

            await _preuniversitaryExamClassroomService.Insert(entity);
            return Ok();
        }

        [HttpPost("aulas/editar")]
        public async Task<IActionResult> EditClassroom(ClassroomViewModel model)
        {
            if (await _preuniversitaryExamClassroomService.AnyClassroomByExam(model.ClassroomId, model.PreuniversitaryExamId, model.Id))
                return BadRequest("El aula ya se encuentra asignada al examen.");

            var entity = await _preuniversitaryExamClassroomService.Get(model.Id.Value);
            entity.ClassroomId = model.ClassroomId;
            entity.Vacancies = model.Vacancies;

            await _preuniversitaryExamClassroomService.Update(entity);
            return Ok();
        }

        [HttpPost("aulas/eliminar")]
        public async Task<IActionResult> DeleteClassroom(Guid id)
        {
            var entity = await _preuniversitaryExamClassroomService.Get(id);
            await _preuniversitaryExamClassroomService.Delete(entity);

            return Ok();
        }

        #endregion

        #region Teachers

        [HttpGet("docentes/get-datatable")]
        public async Task<IActionResult> GetTeachersDatatable(Guid preuniversitaryExamId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryExamTeacherService.GetDatatable(parameters, preuniversitaryExamId);
            return Ok(result);
        }

        [HttpPost("docentes/agregar")]
        public async Task<IActionResult> AddTeacher(ClassroomViewModel model)
        {
            var entities = new List<PreuniversitaryExamTeacher>();

            foreach (var item in model.UsersId)
            {
                if (await _preuniversitaryExamTeacherService.AnyUserByExam(model.PreuniversitaryExamId, item))
                {
                    var user = await _userService.Get(item);
                    return BadRequest($"El usuario {user.FullName} ya se encuentra asignado al examen.");
                }

                var entity = new PreuniversitaryExamTeacher
                {
                    PreuniversitaryExamId = model.PreuniversitaryExamId,
                    UserId = item
                };

                entities.Add(entity);
            }

            await _preuniversitaryExamTeacherService.InsertRange(entities);
            return Ok();
        }

        [HttpPost("docentes/eliminar")]
        public async Task<IActionResult> DeleteTeacher(Guid id)
        {
            var entity = await _preuniversitaryExamTeacherService.Get(id);
            await _preuniversitaryExamTeacherService.Delete(entity);
            return Ok();
        }

        [HttpPost("docentes/asignar-docentes-aleatoriamente")]
        public async Task<IActionResult> AssignTeachersRandomly(Guid preuniversitaryExamId)
        {
            await _preuniversitaryExamTeacherService.AssignTeachersRandomly(preuniversitaryExamId);
            return Ok();
        }

        #endregion

        #region Postulants

        [HttpGet("postulantes/get-datatable")]
        public async Task<IActionResult> GetPostulantsDatatable(Guid preuniversitaryExamId)
        {
            var parameters = _dataTablesService.GetSentParameters();
            var result = await _preuniversitaryExamClassroomPostulantService.GetDatatable(parameters, preuniversitaryExamId);
            return Ok(result);
        }

        [HttpPost("postulantes/asignar-postulantes-aulas-aleatoriamente")]
        public async Task<IActionResult> AssignPostulantsRandomly(Guid preuniversitaryExamId)
        {
            await _preuniversitaryExamClassroomPostulantService.AssignPostulantsRandomly(preuniversitaryExamId);
            return Ok();
        }

        #endregion
    }
}
