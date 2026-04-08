// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
// See the LICENSE file in the project root for more information.

using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using AKDEMIC.CORE.Extensions;
using AKDEMIC.CORE.Helpers;
using AKDEMIC.CORE.Services;
using AKDEMIC.ENTITIES.Models.TeachingManagement;
using AKDEMIC.INTRANET.Areas.Teacher.Models.SyllabusViewModels;
using AKDEMIC.INTRANET.Controllers;
using AKDEMIC.SERVICE.Services.Enrollment.Implementations;
using AKDEMIC.SERVICE.Services.Enrollment.Interfaces;
using AKDEMIC.SERVICE.Services.Generals.Interfaces;
using AKDEMIC.SERVICE.Services.TeachingManagement.Implementations;
using AKDEMIC.SERVICE.Services.TeachingManagement.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.WindowsAzure.Storage.Auth;

namespace AKDEMIC.INTRANET.Areas.Teacher.Controllers
{
    [Authorize(Roles = ConstantHelpers.ROLES.TEACHERS)]
    [Area("Admin")]
    [Route("profesor/silabo")]
    public class SyllabusController : BaseController
    {
        private readonly ISyllabusRequestService _syllabusRequestService;
        private readonly ITermService _termService;
        private readonly IConfigurationService _configurationService;
        private readonly ICourseTermService _courseTermService;
        private readonly IDataTablesService _dataTablesService;
        private readonly ICloudStorageService _cloudStorageService;
        private readonly IUserService _userService;
        private readonly ISyllabusTeacherService _syllabusTeacherService;

        public SyllabusController(
            ISyllabusRequestService syllabusRequestService,
            ITermService termService,
            IConfigurationService configurationService,
            ICourseTermService courseTermService,
            IDataTablesService dataTablesService,
            ICloudStorageService cloudStorageService,
            IUserService userService,
            ISyllabusTeacherService syllabusTeacherService
            )
        {
            _syllabusRequestService = syllabusRequestService;
            _termService = termService;
            _configurationService = configurationService;
            _courseTermService = courseTermService;
            _dataTablesService = dataTablesService;
            _cloudStorageService = cloudStorageService;
            _userService = userService;
            _syllabusTeacherService = syllabusTeacherService;
        }

        [HttpGet("get-solicitudes")]
        public async Task<IActionResult> GetSolicitudes()
        {
            var term = await _termService.GetActiveTerm();
            var parameters = _dataTablesService.GetSentParameters();
            var user = await _userService.GetUserByClaim(User);
            var result = await _syllabusRequestService.GetSyllabusRequestToTeachersDatatable(parameters, user.Id, term.Id, null);
            return Ok(result);
        }

        [DisableRequestSizeLimit]
        [HttpPost("subir-silabo")]
        public async Task<IActionResult> AttachSyllabus(AttachSolicitudeViewModel model)
        {
            try
            {
                var confiValidation = await _configurationService.GetValueByKey(ConstantHelpers.Configuration.TeacherManagement.ENABLED_SYLLABUS_VALIDATION);

                var user = await _userService.GetUserByClaim(User);
                var courseTerm = await _courseTermService.GetByFilters(model.CourseId, model.TermId);

                var syllabusRequest = await _syllabusRequestService.GetAsync(model.SyllabusRequestId);

                if (syllabusRequest.Start.Date > DateTime.UtcNow)
                    return BadRequest($"Se podrá subir sílabos a partir del {syllabusRequest.Start.ToLocalDateFormat()}.");

                if (courseTerm == null)
                    return BadRequest("No se encontró el 'CourseTerm' del curso seleccionado.");

                var entity = new SyllabusTeacher
                {
                    TeacherId = user.Id,
                    CourseTermId = courseTerm.Id,
                    SyllabusRequestId = model.SyllabusRequestId
                };

                if (model.File != null)
                {
                    var extension = Path.GetExtension(model.File.FileName);
                    var filename = $"{Guid.NewGuid()}{extension}";

                    var path = await _cloudStorageService.UploadFile(model.File.OpenReadStream(), ConstantHelpers.CONTAINER_NAMES.SYLLABUS, filename, CORE.Helpers.ConstantHelpers.FileStorage.SystemFolder.TEACHING_MANAGEMENT);
                    entity.Url = path;

                    if (bool.Parse(confiValidation))
                    {
                        entity.Status = ConstantHelpers.SYLLABUS_TEACHER.STATUS.IN_VALIDATION;
                    }
                    else
                    {
                        entity.Status = ConstantHelpers.SYLLABUS_TEACHER.STATUS.PRESENTED;
                    }

                    entity.PresentationDate = DateTime.UtcNow;
                }

                await _syllabusTeacherService.InsertAsync(entity);

                return Ok();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("rehacer")]
        public async Task<IActionResult> Remake(Guid courseId, Guid termId)
        {
            var courseTerm = await _courseTermService.GetFirstByCourseAndeTermId(courseId, termId);
            var syllabusTeacherRequest = await _syllabusTeacherService.GetByCourseTermId(courseTerm.Id);

            var syllabusRequest = await _syllabusRequestService.GetAsync(syllabusTeacherRequest.SyllabusRequestId);

            if (syllabusRequest.Start.Date > DateTime.UtcNow)
                return BadRequest($"No se encuentra dentro del rango de fechas para la solicitud seleccionada.");

            if (!string.IsNullOrEmpty(syllabusTeacherRequest.Url))
                await _cloudStorageService.TryDelete(syllabusTeacherRequest.Url, ConstantHelpers.CONTAINER_NAMES.SYLLABUS);

            await _syllabusTeacherService.Delete(syllabusTeacherRequest);
            return Ok();
        }

        [AllowAnonymous]
        [HttpGet("descargar/{id}")]
        public async Task DownloadSyllabus(Guid id)
        {
            var entity = await _syllabusTeacherService.Get(id);
            var file = entity.Url;
            using (var mem = new MemoryStream())
            {
                var fileName = file;
                await _cloudStorageService.TryDownload(mem, ConstantHelpers.CONTAINER_NAMES.SYLLABUS, fileName);
                // Download file
                var text = $"attachment;filename=\"{fileName}\"";
                Response.Cookies.Append("fileDownload", "true");
                HttpContext.Response.Headers["Content-Disposition"] = text;
                mem.Position = 0;
                await mem.CopyToAsync(HttpContext.Response.Body);
            }
        }
    }
}
